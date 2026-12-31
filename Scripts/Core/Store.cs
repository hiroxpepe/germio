// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Germio.Model;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Manages the runtime Scenario: trigger dispatch, state transitions, and persistence.
    /// G2 idempotency: once=true rules are tracked via History events.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class Store {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        Scenario _scenario;
        Snapshot? _snapshot;
        string   _base_path;
        bool     _is_dirty;
        int      _depth;
        string?  _way;
        State?   _first;
        readonly List<Node> _path = new List<Node>(capacity: 16);

        /// <summary>
        /// The rules with once that have fired since the scene began. It is the rule itself, and not its id, since two nodes may have a rule with the same id.
        /// </summary>
        HashSet<Rule> _fired = new HashSet<Rule>();

        /// <summary>
        /// The signals that rules have asked for: those that come right after the one of now, and those that have to wait.
        /// </summary>
        readonly Queue<string> _soon = new Queue<string>(capacity: 32);

        /// <inheritdoc cref="_soon"/>
        readonly SignalClock _later = new SignalClock();

        /// <summary>
        /// True while the signals of _soon are sent.
        /// </summary>
        bool _is_sending;

        /// <summary>
        /// True when the history is not the same as in the file.
        /// </summary>
        bool _is_history_new;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor (public for unit tests — no file I/O)

        /// <summary>
        /// Constructs a Store with a pre-loaded Scenario.
        /// Used in unit tests to inject state without file access.
        /// </summary>
        public Store(Scenario scenario) {
            _scenario  = scenario;
            _snapshot  = null;
            _base_path = string.Empty;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Events [verb, verb phrase]

        /// <summary>
        /// Fires once a command has requested a node transition.
        /// The string argument is the target node ID.
        /// (past participle: a single, completed happening)
        /// </summary>
        public event Action<string>? TransitionRequested;

        /// <summary>
        /// Fires once a command has requested a notify. The string argument
        /// is a free-form id (e.g. "level_clear") whose meaning is decided
        /// entirely by the game, the same way <see cref="Rule.trigger"/> and
        /// <see cref="HistoryEntry.kind"/> already are.
        /// (past participle: a single, completed happening)
        /// </summary>
        public event Action<string>? NotifyRequested;

        /// <summary>
        /// Fired once for each update_need entry a command holds. germio knows
        /// nothing of animo, so nothing here calls that engine: modio is what
        /// hears this, and turns it into a call to Affect(need, delta).
        /// See modio's own docs/modio_spec.md §7.11.
        /// (past participle: a single, completed happening)
        /// </summary>
        public event Action<string, float>? NeedRequested;

        /// <summary>
        /// Fired once for each request_deed a command holds. germio starts a
        /// deed and hears no more of it: modio is what carries it out, over
        /// however long it takes, and decides how it ends.
        /// See modio's own docs/modio_spec.md §7.11.
        /// (past participle: a single, completed happening)
        /// </summary>
        public event Action<RequestDeed>? DeedRequested;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The scenario data object. Updated after InitializeAsync completes.</summary>
        public Scenario Scenario => _scenario;

        /// <summary>True when the last InitializeAsync found a scenario. When false, the store has no rules.</summary>
        public bool IsLoaded { get; private set; }

        /// <summary>The current runtime snapshot (if loaded).</summary>
        public Snapshot? Snapshot => _snapshot;

        /// <summary>True if state has been mutated since the last save.</summary>
        public bool IsDirty => _is_dirty;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Initializes the store by loading data from disk.
        /// Call this instead of the constructor for production usage.
        /// </summary>
        public async Task InitializeAsync(string base_path) {
            _base_path = base_path;
            var loaded = await Storage.LoadAsync(base_path: base_path);
            IsLoaded = loaded != null;
            if (loaded != null) {
                _scenario = loaded;
                _first = loaded.initial_state.DeepCopy();
                int most = 0;
                foreach (Node node in GetAllNodes()) {
                    foreach (Rule rule in node.rules) { 
                        Evaluator.ReadAhead(condition: rule.condition);
                        if (rule.once) { most++; }
                        if (rule.command?.update_counter?.from != null) { KeptValues.ReadAhead(name: rule.command.update_counter.from); }
                    }
                    foreach (Next next in node.next) { Evaluator.ReadAhead(condition: next.condition); }
                }
                // Its room is made here, so that none is made in the middle of a play.
                _fired = new HashSet<Rule>(capacity: most);
            }
            _is_dirty = false;
        }

        /// <summary>
        /// Sets the snapshot for history recording.
        /// </summary>
        public void SetSnapshot(Snapshot snapshot) {
            _snapshot = snapshot;
            Germio.GermioLog.Write(message: $"[Germio Store] SetSnapshot: snapshot.state.current_node='{snapshot?.state?.current_node ?? "<null>"}'");
            // Phase 5.8 v2 fix6 hotfix8: mirror snapshot.state INTO scenario.initial_state.
            // Evaluator/SceneLoader/Scene all read scenario.initial_state, so without this
            // mirror the loaded snapshot has no effect on rule evaluation or handler dispatch.
            if (snapshot?.state != null && _scenario?.initial_state != null) {
                // hotfix9: current_node is NOT mirrored — Unity Scene is the single
                // source of truth (set by GameSystem from SceneManager.GetActiveScene
                // after this method returns). current_team is also Unity-context info,
                // so it is left to be set by the application layer rather than restored.
                // flags / counters / inventory / persistence ARE mirrored because they
                // are domain state that should survive scene reloads (Phase 5.8 v2 intent).

                _scenario.initial_state.TakeValues(from: snapshot.state);
                Germio.GermioLog.Write(message: $"[Germio Store] SetSnapshot mirrored flags=[{string.Join(",", _scenario.initial_state.flags.Keys)}] to scenario.initial_state (current_node NOT mirrored — Unity Scene is truth)");
            }
        }

        /// <summary>
        /// Begins a scene with a snapshot that was read, or with a fresh one when there is none.
        /// A scene that a rule went to has the values of its way in. Any other start has the values of the scenario, with those that are kept put over them.
        /// </summary>
        /// <param name="loaded">What was read from the disk, or null.</param>
        /// <param name="is_entered">True when this game, in this run, wrote the snapshot for this very scene.</param>
        /// <param name="node_id">The node of the scene, whose own first values are taken too. Null when it is not known.</param>
        public void BeginSnapshot(Snapshot? loaded, bool is_entered = false, string? node_id = null) {
            _first ??= _scenario.initial_state.DeepCopy();
            if (loaded == null) {
                loaded = new Snapshot { state = firstOf(node_id: node_id) };
            } else if (!is_entered) {
                loaded.state = firstWithKept(from: loaded.state, node_id: node_id, is_full: false);
            }
            SetSnapshot(snapshot: loaded);
            forget();
            _is_history_new = false;
        }

        /// <summary>
        /// Goes into a node. The values that are kept go with it. All others begin again, and so do the rules with once.
        /// </summary>
        /// <param name="node_id">The node.</param>
        public void EnterNode(string node_id) {
            // The values begin again, so the rules that fire once do too, and what waits is of the scene before.
            forget();
            if (_snapshot != null) {
                // A store that did not begin by BeginSnapshot has no first values to go back to.
                if (_first != null) { _scenario.initial_state.TakeValues(from: firstWithKept(from: _scenario.initial_state, node_id: node_id, is_full: true)); }
                _snapshot.state.current_node = node_id;
            }
            _scenario.initial_state.current_node = node_id;
            MarkDirty();
        }

        /// <summary>
        /// Puts the values of now into the snapshot, as those with which the scene begins. It comes after the rules of the way in.
        /// </summary>
        public void WriteFirstValuesOfScene() {
            if (_snapshot == null || _first == null) { return; }
            _snapshot.state = _scenario.initial_state.DeepCopy();
            // A value that a rule took away is written down as 0. A name that is not in a file is a new one of the game.
            KeptValues.Copy(names: _scenario.keep, from: _scenario.initial_state, to: _snapshot.state, is_full: true);
        }

        /// <summary>
        /// Puts the values that are kept into the snapshot, before the same scene is read again. The history is in the snapshot at all times.
        /// </summary>
        /// <returns>False when the game keeps nothing and the history is the same as before, so nothing has to be written.</returns>
        public bool KeepValues() {
            if (_snapshot == null || (_scenario.keep.Count == 0 && !_is_history_new)) { return false; }
            KeptValues.Copy(names: _scenario.keep, from: _scenario.initial_state, to: _snapshot.state, is_full: true);
            return true;
        }

        /// <summary>
        /// Persists state to disk if dirty.
        /// </summary>
        public async Task SaveAsync(bool encrypt = false) {
            if (!_is_dirty) { return; }
            await Storage.SaveAsync(data: _scenario, encrypt: encrypt, base_path: _base_path);
            _is_dirty = false;
        }

        /// <summary>
        /// Marks state as needing save.
        /// Called by Executor after any mutation.
        /// </summary>
        public void MarkDirty() {
            _is_dirty = true;
        }

        /// <summary>
        /// Dispatches a trigger ID against the rules of the current node, and then against those of the nodes above it.
        /// A rule stands for one above it with the same id. All rules do their part, and then the store goes to one scene at most: the first that was asked for.
        /// When no rule asked for one, it goes to the first entry of next whose condition is true.
        /// G2 once-guard: a rule with once=true fires at most one time from the start of a scene to its end.
        /// </summary>
        /// <param name="trigger_id">The trigger identifier, e.g. "vol_goal".</param>
        /// <param name="actor">
        /// Whose call this is. Empty (default) means the world's own call.
        /// A rule with an empty actor fires whoever calls; a rule naming an actor
        /// fires only when that same actor calls. See modio's own docs/modio_spec.md.
        /// </param>
        /// <returns>True when a rule went to a scene that is there.</returns>
        public bool DispatchTrigger(string trigger_id, string actor = "") {
            string current_id = _scenario.initial_state.current_node;
            // One list is used again and again. A signal that is sent inside of another one gets its own.
            List<Node> path = _depth == 0 ? _path : new List<Node>();
            path.Clear();
            if (!findPath(node: _scenario.root, node_id: current_id, path: path)) {
                Germio.GermioLog.Write(message: $"[Germio Store] DispatchTrigger('{trigger_id}'): node '{current_id}' not found");
                return false;
            }
            if (Germio.GermioLog.Detailed) {
                Germio.GermioLog.Write(message: $"[Germio Store] DispatchTrigger('{trigger_id}') on '{current_id}' ({path[0].rules.Count} rules)");
            }

            // A fault in a listener may have left a way here.
            if (_depth == 0) { _way = null; }
            int matched = 0;
            _depth++;
            try {
                for (int at = 0; at < path.Count; at++) {
                    foreach (var rule in path[at].rules) {
                        if (rule.trigger != trigger_id || hasNearer(path: path, at: at, rule_id: rule.id)) { continue; }
                        matched++;
                        ask(rule: rule, actor: actor);
                    }
                }
                if (_depth == 1 && _way == null) { askNext(node: path[0]); }
            } finally {
                _depth--;
            }
            if (matched == 0 && Germio.GermioLog.Detailed) {
                Germio.GermioLog.Write(message: $"[Germio Store]   no rules with trigger='{trigger_id}'");
            }

            bool is_away = _way != null;
            if (_depth == 0 && _way != null) {
                string target_id = _way;
                _way = null;
                TransitionRequested?.Invoke(target_id);
            }
            // They come after all rules of the signal. When it went to another scene, that scene has forgotten them.
            return (_depth == 0 && !is_away && _soon.Count > 0 && sendSoon()) || is_away;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods - Node lookup

        /// <summary>
        /// Recursively searches the scenario tree for a node with the given ID.
        /// </summary>
        public Node? FindNode(string node_id) {
            return findNodeRecursive(node: _scenario.root, node_id: node_id);
        }

        /// <summary>
        /// Returns the next node based on the current node's transitions.
        /// Evaluates the conditions and returns the first matching transition's target.
        /// Returns null if no transition matches or current node not found.
        /// </summary>
        public Node? GetNextNode(string current_node_id) {
            Node? current = FindNode(node_id: current_node_id);
            if (current == null) {
                return null;
            }
            foreach (Next transition in current.next) {
                // For now, we only check unconditional transitions.
                // The Evaluator handles conditional logic at runtime.
                if (string.IsNullOrEmpty(transition.condition)) {
                    return FindNode(node_id: transition.id);
                }
            }
            // If all transitions are conditional, return the first one without evaluation.
            // The caller (Evaluator) is responsible for condition evaluation.
            if (current.next.Count > 0) {
                return FindNode(node_id: current.next[0].id);
            }
            return null;
        }

        /// <summary>
        /// Recursively collects all nodes in the scenario tree.
        /// </summary>
        public List<Node> GetAllNodes() {
            var nodes = new List<Node>();
            collectNodesRecursive(node: _scenario.root, nodes: nodes);
            return nodes;
        }

        /// <summary>
        /// Collects only leaf nodes (nodes with no children) from the scenario tree.
        /// </summary>
        public List<Node> GetLeafNodes() {
            var leaves = new List<Node>();
            collectLeafNodesRecursive(node: _scenario.root, leaves: leaves);
            return leaves;
        }

        /// <summary>
        /// Gets the depth of a node from the root (root depth is 0).
        /// Returns -1 if the node is not found.
        /// </summary>
        public int GetNodeDepth(string node_id) {
            return getNodeDepthRecursive(node: _scenario.root, node_id: node_id, depth: 0);
        }

        /// <summary>
        /// Gets the list of ancestor nodes from the root down to (but not including) the target node.
        /// Returns an empty list if the node is not found or is the root.
        /// </summary>
        public List<Node> GetAncestors(string node_id) {
            var ancestors = new List<Node>();
            findAncestorsRecursive(node: _scenario.root, node_id: node_id, path: ancestors);
            return ancestors;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods - History

        /// <summary>
        /// Records a history event into the current Snapshot.
        /// Trims oldest entries if max_entries is exceeded.
        /// </summary>
        public void RecordHistoryEvent(string kind, string target_id) {
            if (_snapshot == null) {
                return;
            }
            HistoryEntry entry = new HistoryEntry {
                kind = kind,
                target_id = target_id,
                timestamp = getElapsedTime()
            };
            _snapshot.history.entries.Add(item: entry);
            _is_history_new = true;
            // Trim if exceeded
            while (_snapshot.history.entries.Count > _snapshot.history.max_entries) {
                _snapshot.history.entries.RemoveAt(index: 0);
            }
        }

        /// <summary>
        /// Puts down a signal that a rule asks for. Called by Executor for request_signal.
        /// </summary>
        /// <param name="id">The name of the signal.</param>
        /// <param name="after">In how many seconds of play it is sent. 0 is right after the rules of the signal of now.</param>
        public void RequestSignal(string id, float after) {
            if (after > 0f) { _later.Add(id: id, after: after); } else { _soon.Enqueue(item: id); }
        }

        /// <summary>
        /// Lets time go by for the signals that wait, and sends those whose time has come. GameSystem calls it in each frame.
        /// </summary>
        /// <param name="seconds">The time of the frame. In a pause it is 0.</param>
        public void StepSignals(float seconds) {
            _later.Step(seconds: seconds);
            while (_later.Take(id: out string id)) {
                if (DispatchTrigger(trigger_id: id)) { return; }
            }
        }

        /// <summary>
        /// Takes all entries out of the history. Called by Executor for reset_history.
        /// </summary>
        public void ClearHistory() {
            if (_snapshot == null) { return; }
            _snapshot.history.entries.Clear();
            _is_history_new = true;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods - Existing (unchanged)

        /// <summary>
        /// Fires the TransitionRequested event with the given target ID. Inside of a signal it waits till all rules have done their part, and only the first scene that is asked for counts.
        /// Called by Executor for request_transition commands.
        /// </summary>
        public void RequestTransition(string target_id) {
            // A node that has no scene is no way, so the next one may be taken.
            if (_depth > 0 && !string.IsNullOrEmpty(value: FindNode(node_id: target_id)?.scene)) {
                _way ??= target_id;
                return;
            }
            TransitionRequested?.Invoke(target_id);
        }

        /// <summary>
        /// Fires the NeedRequested event with the given need key and delta.
        /// Called by Executor, once for each update_need entry.
        /// </summary>
        public void RequestNeed(string key, float delta) {
            NeedRequested?.Invoke(key, delta);
        }

        /// <summary>
        /// Fires the DeedRequested event with the given deed.
        /// Called by Executor for request_deed commands.
        /// </summary>
        public void RequestDeedStart(RequestDeed deed) {
            DeedRequested?.Invoke(deed);
        }

        /// <summary>
        /// Fires the NotifyRequested event with the given notify id.
        /// Called by Executor for request_notify commands.
        /// </summary>
        public void RequestNotify(string notify_id) {
            NotifyRequested?.Invoke(notify_id);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>
        /// The values that a node starts with: those of the scenario, and over them those of each node on the way down to it.
        /// </summary>
        State firstOf(string? node_id) {
            State made = _first!.DeepCopy();
            var path = new List<Node>();
            if (node_id == null || !findPath(node: _scenario.root, node_id: node_id, path: path)) { return made; }
            for (int i = path.Count - 1; i >= 0; i--) {
                if (path[i].initial_state != null) { made.PutOver(from: path[i].initial_state!); }
            }
            return made;
        }

        /// <summary>
        /// Forgets which rules have fired, and the signals that wait.
        /// </summary>
        void forget() {
            _fired.Clear();
            _soon.Clear();
            _is_sending = false;
            _later.Clear();
        }

        /// <summary>
        /// Sends the signals that rules have asked for with no time, one after the other. It stops when one of them goes to another scene, or when they go round for ever.
        /// </summary>
        /// <returns>True when one went to another scene.</returns>
        bool sendSoon() {
            const int MOST = 16;
            if (_is_sending) { return false; }
            _is_sending = true;
            bool is_away = false;
            try {
                for (int i = 0; i < MOST && !is_away && _soon.Count > 0; i++) { is_away = DispatchTrigger(trigger_id: _soon.Dequeue()); }
                if (_soon.Count > 0 && !is_away) { Germio.GermioLog.Write(message: $"[Germio Store] signals send one another for ever, so '{_soon.Peek()}' is not sent"); }
            } finally {
                _soon.Clear();
                _is_sending = false;
            }
            return is_away;
        }

        /// <summary>
        /// The values that the scenario starts with, with those that are kept put over them.
        /// </summary>
        State firstWithKept(State from, string? node_id, bool is_full) {
            State made = firstOf(node_id: node_id);
            made.current_node = from.current_node;
            made.current_team = from.current_team;
            KeptValues.Copy(names: _scenario.keep, from: from, to: made, is_full: is_full);
            return made;
        }

        /// <summary>
        /// Asks one rule, and runs its command when all of it says yes.
        /// </summary>
        void ask(Rule rule, string actor) {
            // A rule with no actor belongs to the world, and fires whoever calls.
            // A rule naming an actor fires only when that same actor calls.
            if (!string.IsNullOrEmpty(value: rule.actor) && rule.actor != actor) {
                if (Germio.GermioLog.Detailed) {
                    Germio.GermioLog.Write(message: $"[Germio Store]   rule '{rule.id}' skipped (actor '{rule.actor}' does not match '{actor}')");
                }
                return;
            }
            if (rule.once && _fired.Contains(item: rule)) {
                if (Germio.GermioLog.Detailed) {
                    Germio.GermioLog.Write(message: $"[Germio Store]   rule '{rule.id}' skipped (once + already fired)");
                }
                return;
            }

            bool condition_ok = Evaluator.Evaluate(condition: rule.condition, state: _scenario.initial_state, history: _snapshot?.history);
            if (Germio.GermioLog.Detailed) {
                Germio.GermioLog.Write(message: $"[Germio Store]   rule '{rule.id}' trigger matched, condition='{rule.condition}' → {condition_ok}");
            }
            if (!condition_ok) { return; }

            if (Germio.GermioLog.Detailed) {
                Germio.GermioLog.Write(message: $"[Germio Store]   rule '{rule.id}' executing command ({rule.command?.ToLogString() ?? "(none)"})");
            }
            // It is put down before the command, since the command may send the same signal again.
            if (rule.once) { _fired.Add(item: rule); }
            Executor.Execute(command: rule.command, store: this);
            if (rule.once) {
                RecordHistoryEvent(kind: "rule_fire", target_id: rule.id);
            }
        }

        /// <summary>
        /// Goes to the first entry of next whose condition is true. One with no condition never goes by itself.
        /// </summary>
        void askNext(Node node) {
            foreach (Next one in node.next) {
                if (string.IsNullOrWhiteSpace(value: one.condition)) { continue; }
                if (string.IsNullOrEmpty(value: FindNode(node_id: one.id)?.scene)) { continue; }
                if (Evaluator.Evaluate(condition: one.condition, state: _scenario.initial_state, history: _snapshot?.history)) {
                    _way = one.id;
                    return;
                }
            }
        }

        /// <summary>
        /// True when a node that is nearer has a rule with this id. That one stands for it.
        /// </summary>
        bool hasNearer(List<Node> path, int at, string rule_id) {
            if (string.IsNullOrEmpty(value: rule_id)) { return false; }
            for (int i = 0; i < at; i++) {
                foreach (var rule in path[i].rules) {
                    if (rule.id == rule_id) { return true; }
                }
            }
            return false;
        }

        /// <summary>
        /// Puts a node, and all nodes above it, into the list. The node itself is the first.
        /// </summary>
        bool findPath(Node node, string node_id, List<Node> path) {
            bool is_here = node.id == node_id;
            if (!is_here) {
                foreach (Node child in node.children) {
                    if (findPath(node: child, node_id: node_id, path: path)) {
                        is_here = true;
                        break;
                    }
                }
            }
            if (is_here) { path.Add(item: node); }
            return is_here;
        }

        /// <summary>
        /// Recursive helper for FindNode.
        /// </summary>
        Node? findNodeRecursive(Node node, string node_id) {
            if (node.id == node_id) {
                return node;
            }
            foreach (Node child in node.children) {
                Node? found = findNodeRecursive(node: child, node_id: node_id);
                if (found != null) {
                    return found;
                }
            }
            return null;
        }

        /// <summary>
        /// Recursive helper for GetAllNodes.
        /// </summary>
        void collectNodesRecursive(Node node, List<Node> nodes) {
            nodes.Add(item: node);
            foreach (Node child in node.children) {
                collectNodesRecursive(node: child, nodes: nodes);
            }
        }

        /// <summary>
        /// Recursive helper for GetLeafNodes.
        /// </summary>
        void collectLeafNodesRecursive(Node node, List<Node> leaves) {
            if (node.children.Count == 0) {
                leaves.Add(item: node);
                return;
            }
            foreach (Node child in node.children) {
                collectLeafNodesRecursive(node: child, leaves: leaves);
            }
        }

        /// <summary>
        /// Recursive helper for GetNodeDepth.
        /// </summary>
        int getNodeDepthRecursive(Node node, string node_id, int depth) {
            if (node.id == node_id) {
                return depth;
            }
            foreach (Node child in node.children) {
                int found = getNodeDepthRecursive(node: child, node_id: node_id, depth: depth + 1);
                if (found != -1) {
                    return found;
                }
            }
            return -1;
        }

        /// <summary>
        /// Recursive helper for GetAncestors.
        /// </summary>
        bool findAncestorsRecursive(Node node, string node_id, List<Node> path) {
            if (node.id == node_id) {
                return true;
            }
            foreach (Node child in node.children) {
                path.Add(item: node);
                if (findAncestorsRecursive(node: child, node_id: node_id, path: path)) {
                    return true;
                }
                path.RemoveAt(index: path.Count - 1);
            }
            return false;
        }

        /// <summary>
        /// Returns the elapsed time since the session started.
        /// Used for history timestamps.
        /// </summary>
        float getElapsedTime() {
#if UNITY_5_3_OR_NEWER
            return UnityEngine.Time.realtimeSinceStartup;
#else
            // For non-Unity test builds
            return 0.0f;
#endif
        }
    }
}