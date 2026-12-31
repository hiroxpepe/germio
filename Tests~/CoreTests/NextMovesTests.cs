// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using NUnit.Framework;
using Germio.Core;
using Germio.Model;
using Germio.Systems;

namespace Germio.Tests.Core {
    /// <summary>
    /// A `next` with a condition that is true goes to its node, and a condition makes no memory (TASK-127).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class NextMovesTests {
        [Test]
        public void Next_Goes_WhenItsConditionIsTrue() {
            (Store store, List<string> scenes) = make(next("two", "flags.goal"));
            Assert.That(store.DispatchTrigger(trigger_id: "any"), Is.False);
            store.Scenario.initial_state.flags["goal"] = true;
            Assert.That(store.DispatchTrigger(trigger_id: "any"), Is.True);
            Assert.That(scenes, Is.EqualTo(new[] { "Two" }));
        }

        // The rules of the signal come first, so what they change is seen at once.
        [Test]
        public void Next_SeesWhatTheRulesOfTheSignalChanged() {
            (Store store, List<string> scenes) = make(next("two", "flags.goal"));
            store.FindNode(node_id: "one")!.rules.Add(new Rule { id = "r", trigger = "vol_goal", command = new Command { set_flag = new SetFlag { key = "goal", value = true } } });
            store.DispatchTrigger(trigger_id: "vol_goal");
            Assert.That(scenes, Is.EqualTo(new[] { "Two" }));
        }

        [Test]
        public void Next_TakesTheFirstThatIsTrue() {
            (Store store, List<string> scenes) = make(next("one", "flags.no"), next("three", "flags.goal"), next("two", "flags.goal"));
            store.Scenario.initial_state.flags["goal"] = true;
            store.DispatchTrigger(trigger_id: "any");
            Assert.That(scenes, Is.EqualTo(new[] { "Three" }));
        }

        [Test]
        public void Next_IsNotAsked_WhenARuleGoesToAScene() {
            (Store store, List<string> scenes) = make(next("two", "flags.goal"));
            store.Scenario.initial_state.flags["goal"] = true;
            store.FindNode(node_id: "one")!.rules.Add(new Rule { id = "r", trigger = "t", command = new Command { request_transition = "three" } });
            store.DispatchTrigger(trigger_id: "t");
            Assert.That(scenes, Is.EqualTo(new[] { "Three" }));
        }

        [TestCase(""), TestCase("  "), TestCase("flags.goal &&"), TestCase("no words of ours")]
        public void Next_WithNoGoodCondition_NeverGoes(string condition) {
            (Store store, List<string> scenes) = make(next("two", condition));
            store.Scenario.initial_state.flags["goal"] = true;
            Assert.That(store.DispatchTrigger(trigger_id: "any"), Is.False);
            Assert.That(scenes, Is.Empty);
        }

        // A target with no scene is no way. The next one is looked at.
        [Test]
        public void Next_GoesOn_WhenATargetHasNoScene() {
            (Store store, List<string> scenes) = make(next("root", "flags.goal"), next("nothing", "flags.goal"), next("two", "flags.goal"));
            store.Scenario.initial_state.flags["goal"] = true;
            store.DispatchTrigger(trigger_id: "any");
            Assert.That(scenes, Is.EqualTo(new[] { "Two" }));
        }

        // The goal of the level before is not that of the next one, so the game does not run through all of them.
        [Test]
        public void Next_StopsInTheNextLevel() {
            (Store store, List<string> scenes) = make(next("two", "flags.goal"));
            store.FindNode(node_id: "two")!.next.Add(next("three", "flags.goal"));
            store.BeginSnapshot(loaded: null);
            store.Scenario.initial_state.flags["goal"] = true;
            store.DispatchTrigger(trigger_id: "any");
            Assert.That(scenes, Is.EqualTo(new[] { "Two" }));
        }

        [Test]
        public void Next_ReadsTheHistory() {
            (Store store, List<string> scenes) = make(next("two", "history.count(kind=fall) >= 3"));
            store.BeginSnapshot(loaded: null);
            store.FindNode(node_id: "one")!.rules.Add(new Rule { id = "r", trigger = "sig_despawn", once = false, command = new Command { record_event = new RecordEvent { kind = "fall", target_id = "one" } } });
            for (int i = 0; i < 3; i++) {
                Assert.That(scenes, Is.Empty);
                store.DispatchTrigger(trigger_id: "sig_despawn");
            }
            Assert.That(scenes, Is.EqualTo(new[] { "Two" }));
        }

        [Test]
        public void Next_InsideOfASignal_WaitsForTheFirstOne() {
            (Store store, List<string> scenes) = make(next("two", "flags.goal"));
            store.Scenario.initial_state.flags["goal"] = true;
            store.FindNode(node_id: "one")!.rules.AddRange(new[] {
                new Rule { id = "a", trigger = "t", command = new Command { request_notify = "call" } }, new Rule { id = "b", trigger = "t", command = new Command { request_transition = "three" } } });
            store.NotifyRequested += _ => store.DispatchTrigger(trigger_id: "other");
            store.DispatchTrigger(trigger_id: "t");
            Assert.That(scenes, Is.EqualTo(new[] { "Three" }));
        }

        // The conditions are read one time, and kept. So neither a rule nor a `next` makes memory.
        [TestCase("flags.on == true"), TestCase("counters.coin >= 5 && !flags.no"), TestCase("history.count(kind=clear) > 500 || history.has(kind=other)"), TestCase("history.time_since(kind=clear) > 9 && history.session_count() >= 2"), TestCase("not right (")]
        public void Condition_MakesNoMemory(string condition) {
            (Store store, _) = make(next("two", "flags.no && " + condition));
            store.BeginSnapshot(loaded: null);
            for (int i = 0; i < 100; i++) { store.RecordHistoryEvent(kind: "clear", target_id: "one"); }
            store.FindNode(node_id: "one")!.rules.Add(new Rule { id = "r", trigger = "t", condition = condition, once = false, command = new Command() });
            for (int i = 0; i < 10; i++) { store.DispatchTrigger(trigger_id: "t"); }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 100; i++) { store.DispatchTrigger(trigger_id: "t"); }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        // They are read when the file is read. So the first signal in the middle of a play makes no memory either.
        [Test]
        public void Condition_IsReadBeforeTheFirstSignal() {
            string folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "ahead_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            File.WriteAllText(Path.Combine(folder, "germio.json"), "{ \"initial_state\": { \"current_node\": \"one\", \"counters\": { \"coin\": 1 } }, \"root\": { \"id\": \"one\", \"scene\": \"One\", "
                + "\"next\": [ { \"id\": \"one\", \"condition\": \"counters.coin >= 98765\" } ], \"rules\": [ { \"id\": \"r\", \"trigger\": \"t\", \"condition\": \"counters.coin >= 87654\", \"once\": false } ] } }");
            var store = new Store(scenario: new Scenario());
            store.InitializeAsync(base_path: folder).Wait();
            store.DispatchTrigger(trigger_id: "a signal of no rule before");
            // The way through the code has been gone. What is left is the two conditions.
            Assert.That(Evaluator.IsRead(condition: "counters.coin >= 98765"), Is.True);
            Assert.That(Evaluator.IsRead(condition: "counters.coin >= 87654"), Is.True);
            Assert.That(Evaluator.IsRead(condition: "counters.coin >= 76543"), Is.False);
            Directory.Delete(folder, recursive: true);
        }

        [TestCase("history.last(kind=clear).timestamp > 100", false), TestCase("history.last(kind=clear).timestamp > 5", true), TestCase("history.last(kind=clear).timestamp", true), TestCase("history.last(kind=fall).timestamp", false), TestCase("history.last(kind=clear).target_id", true)]
        public void Last_IsReadAsThePaperSays(string condition, bool is_true) {
            var history = new History { entries = { new HistoryEntry { kind = "clear", target_id = "one", timestamp = 200f }, new HistoryEntry { kind = "clear", target_id = "two", timestamp = 9f } } };
            Assert.That(Evaluator.Evaluate(condition: condition, state: new State(), history: history), Is.EqualTo(is_true));
        }

        // The book for the LLM shows `next` in most of its patterns. Each of them has to go where it says.
        [Test]
        public void Cookbook_EachNextGoesWhereItSays() {
            string book = File.ReadAllText(Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../docs/dsl_cookbook.md")));
            int gone = 0;
            var stays = new List<string>();
            foreach (Match one in Regex.Matches(book, @"```json\s*\n(.*?)\n```", RegexOptions.Singleline)) {
                Scenario? scenario = null;
                try { scenario = JsonConvert.DeserializeObject<Scenario>(one.Groups[1].Value); } catch (JsonException) { }
                if (scenario == null || scenario.root.id.Length == 0) { continue; }
                foreach (Node node in new Store(scenario: scenario).GetAllNodes()) {
                    foreach (Next next in node.next) {
                        // An empty one is a line for the picture. V040 looks after it.
                        if (next.condition.Length == 0) { Assert.That(Validator.Validate(scenario: scenario).Where(x => x.RuleID == "V040"), Is.Empty); continue; }
                        if (isReached(one.Groups[1].Value, node.id, next)) { gone++; } else { stays.Add($"{node.id} -> {next.id} [{next.condition}]"); }
                    }
                }
            }
            Assert.That(stays, Is.Empty, $"{gone} go");
            Assert.That(gone, Is.GreaterThan(30));
        }

        // A value that one level sets, and another one reads, has to be in `keep`.
        [Test]
        public void Cookbook_KeepsWhatGoesFromLevelToLevel() {
            string book = File.ReadAllText(Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../docs/dsl_cookbook.md")));
            var lost = new List<string>();
            foreach (Match one in Regex.Matches(book, @"```json\s*\n(.*?)\n```", RegexOptions.Singleline)) {
                Scenario? scenario = null;
                try { scenario = JsonConvert.DeserializeObject<Scenario>(one.Groups[1].Value); } catch (JsonException) { }
                if (scenario == null) { continue; }
                var places = new Store(scenario: scenario).GetAllNodes().Where(node => node.scene.Length > 0).SelectMany(node => {
                    string text = JsonConvert.SerializeObject(new { node.next, node.rules });
                    var read = Regex.Matches(text, @"(flags|counters|inventory)\.\w+").Select(x => x.Value);
                    var set = node.rules.Select(x => x.command).SelectMany(x => new[] { $"flags.{x.set_flag?.key}", $"counters.{x.update_counter?.key}", $"inventory.{x.update_inventory?.key}" }).Where(x => !x.EndsWith("."));
                    return read.Concat(set).Distinct().Select(name => (name, node.id));
                });
                lost.AddRange(places.GroupBy(x => x.name).Where(x => x.Count() > 1 && !scenario.keep.Contains(x.Key)).Select(x => x.Key));
            }
            Assert.That(lost, Is.Empty);
        }

        [TestCase("", true), TestCase("flags.goal", false)]
        public void Check_TellsOfANextThatNeverGoes(string condition, bool is_told) {
            (Store store, _) = make(next("two", condition));
            var found = Validator.Validate(scenario: store.Scenario).Where(x => x.RuleID == "V040").ToList();
            Assert.That(found.Any(), Is.EqualTo(is_told));
            if (is_told) { Assert.That(found[0].Severity, Is.EqualTo(ValidationLevel.Warning)); }
        }

        // With a rule that goes there, an empty one is a line for the picture, and it is right.
        [TestCase("one"), TestCase("root")]
        public void Check_SaysNothing_WhenARuleGoesThere(string at) {
            (Store store, _) = make(next("two", ""));
            store.FindNode(node_id: at)!.rules.Add(new Rule { id = "r", trigger = "t", command = new Command { request_transition = "two" } });
            Assert.That(Validator.Validate(scenario: store.Scenario).Where(x => x.RuleID == "V040"), Is.Empty);
        }

        // From the title to a level and back is how a game goes.
        [TestCase("flags.goal", false), TestCase("", true)]
        public void Check_AllowsARoundWithConditions(string condition, bool is_told) {
            (Store store, _) = make(next("two", condition));
            store.FindNode(node_id: "two")!.next.Add(next("one", condition));
            Assert.That(Validator.Validate(scenario: store.Scenario).Any(x => x.RuleID == "V012"), Is.EqualTo(is_told));
        }

        // Looks for a state with which this one is the first that is true, and sends a signal then.
        static bool isReached(string json, string node_id, Next to) {
            var flags = Regex.Matches(json, @"flags\.(\w+)").Select(x => x.Groups[1].Value).Distinct().ToList();
            var numbers = Regex.Matches(json, @"(counters|inventory)\.(\w+)").Select(x => (group: x.Groups[1].Value, key: x.Groups[2].Value)).Distinct().ToList();
            var events = Regex.Matches(json, @"kind=([\w]+)(?:, target_id=([\w]+))?").Select(x => (kind: x.Groups[1].Value, id: x.Groups[2].Value)).Distinct().ToList();
            var random = new Random(1);
            Scenario scenario = JsonConvert.DeserializeObject<Scenario>(json)!;
            State first = scenario.initial_state.DeepCopy(), state = scenario.initial_state;
            for (int run = 0; run < 3000; run++) {
                state.TakeValues(from: first);
                state.current_node = node_id;
                foreach (string flag in flags) { state.flags[flag] = random.Next(2) == 0; }
                int[] some = { 0, 1, 2, 3, 5, 10, 30, 50, 100, 500, 1000, 10000 };
                foreach (var one in numbers) {
                    if (one.group == "counters") { state.counters[one.key] = some[random.Next(some.Length)]; } else { state.inventory[one.key] = some[random.Next(some.Length)]; }
                }
                state.counters["_session_count"] = random.Next(4);
                var snapshot = new Snapshot { state = state.DeepCopy() };
                foreach (var one in events) {
                    int many = random.Next(2) * some[random.Next(6)];
                    for (int i = 0; i < many; i++) { snapshot.history.entries.Add(new HistoryEntry { kind = one.kind, target_id = one.id, timestamp = some[random.Next(some.Length)] }); }
                }
                if (!Evaluator.Evaluate(condition: to.condition, state: state, history: snapshot.history)) { continue; }
                var store = new Store(scenario: scenario);
                store.SetSnapshot(snapshot: snapshot);
                string? went = null;
                store.TransitionRequested += x => went = x;
                store.DispatchTrigger(trigger_id: "a signal of no rule");
                if (went == to.id) { return true; }
            }
            return false;
        }

        static Next next(string id, string condition) {
            return new Next { id = id, condition = condition };
        }

        static (Store Store, List<string> Scenes) make(params Next[] ways) {
            var one = new Node { id = "one", kind = "level", scene = "One" };
            one.next.AddRange(ways);
            var scenario = new Scenario { root = new Node { id = "root", kind = "world", children = {
                one, new Node { id = "two", kind = "level", scene = "Two" }, new Node { id = "three", kind = "level", scene = "Three" } } } };
            scenario.initial_state.current_node = "one";
            scenario.initial_state.flags["goal"] = false;
            var store = new Store(scenario: scenario);
            var scenes = new List<string>();
            _ = new SceneLoader(store: store, load_scene: scenes.Add);
            return (store, scenes);
        }
    }
}
