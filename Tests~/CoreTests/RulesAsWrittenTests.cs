// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using Germio.Core;
using Germio.Model;
using Germio.Systems;

namespace Germio.Tests.Core {
    /// <summary>
    /// The rules do what the papers say (TASK-124): they read the history, the first values are there, and a fall goes the way of the rules.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class RulesAsWrittenTests {
        const string DONE = "history.has(kind=clear, target_id=one)";

        [TestCase(DONE, true), TestCase("!" + DONE, false), TestCase("flags.on && history.count(kind=clear) >= 1", true), TestCase("history.has(kind=clear, target_id=two)", false)]
        public void Rule_ReadsTheHistory(string condition, bool is_heard) {
            (Store store, List<string> heard) = make(rule("t", condition, new Command { request_notify = "yes" }));
            store.BeginSnapshot(loaded: new Snapshot { state = store.Scenario.initial_state.DeepCopy() });
            store.RecordHistoryEvent(kind: "clear", target_id: "one");
            store.DispatchTrigger(trigger_id: "t");
            Assert.That(heard, Is.EqualTo(is_heard ? new[] { "yes" } : Array.Empty<string>()));
        }

        [Test]
        public void Rule_ReadsWhatTheRuleBeforeItPutThere() {
            (Store store, List<string> heard) = make(
                rule("t", "", new Command { record_event = new RecordEvent { kind = "clear", target_id = "one" } }),
                rule("t", DONE, new Command { request_notify = "yes" }));
            store.BeginSnapshot(loaded: null);
            store.DispatchTrigger(trigger_id: "t");
            Assert.That(heard, Is.EqualTo(new[] { "yes" }));
        }

        [TestCase(0, false), TestCase(1, true), TestCase(2, true)]
        public void Count_WithNoNumber_IsTheSameInAllPlaces(int many, bool is_true) {
            var history = new History();
            for (int i = 0; i < many; i++) {
                history.entries.Add(new HistoryEntry { kind = "clear" });
            }
            var state = new State();
            state.flags["on"] = true;
            const string COUNT = "history.count(kind=clear)";
            Assert.That(Evaluator.Evaluate(condition: COUNT, state: state, history: history), Is.EqualTo(is_true));
            Assert.That(Evaluator.Evaluate(condition: COUNT + " && flags.on", state: state, history: history), Is.EqualTo(is_true));
            Assert.That(Evaluator.Evaluate(condition: "flags.off || " + COUNT, state: state, history: history), Is.EqualTo(is_true));
            Assert.That(Evaluator.Evaluate(condition: "!" + COUNT, state: state, history: history), Is.EqualTo(!is_true));
        }

        [Test]
        public void FirstStart_HasTheValuesOfTheScenario() {
            (Store store, _) = make();
            store.Scenario.initial_state.counters["life"] = 3f;
            store.Scenario.initial_state.inventory["key"] = 1;
            store.Scenario.initial_state.persistence["name"] = "cat";
            store.BeginSnapshot(loaded: null);
            Assert.That(store.Scenario.initial_state.counters["life"], Is.EqualTo(3f));
            Assert.That(store.Scenario.initial_state.flags["on"], Is.True);
            Assert.That(store.Snapshot!.state.inventory["key"], Is.EqualTo(1));
            Assert.That(store.Snapshot.state.persistence["name"], Is.EqualTo("cat"));
        }

        // The Snapshot has a copy. So what the first scene changes is not written down as the first values.
        [Test]
        public void FirstStart_KeepsTheStateOfTheSnapshotApart() {
            (Store store, _) = make();
            store.Scenario.initial_state.counters["life"] = 3f;
            store.BeginSnapshot(loaded: null);
            store.Scenario.initial_state.counters["life"] = 1f;
            Assert.That(store.Snapshot!.state.counters["life"], Is.EqualTo(3f));
        }

        [Test]
        public void Snapshot_ThatWasRead_IsUsedAsItIs() {
            (Store store, _) = make();
            var read = new Snapshot();
            read.state.counters["life"] = 2f;
            store.BeginSnapshot(loaded: read);
            Assert.That(store.Snapshot, Is.SameAs(read));
            Assert.That(store.Scenario.initial_state.counters["life"], Is.EqualTo(2f));
        }

        [TestCase("one", true), TestCase("two", true), TestCase("group", false), TestCase("nothing", false)]
        public void Signal_SaysIfARuleWentToAScene(string to, bool went) {
            (Store store, _) = make(rule("t", "", new Command { request_transition = to }));
            Assert.That(new Bus(store: store).Publish(signal_id: "t"), Is.EqualTo(went));
        }

        [Test]
        public void Signal_SaysNo_WhenNoRuleGoesAnywhere() {
            (Store store, List<string> heard) = make(rule("t", "", new Command { request_notify = "less" }), rule("t", "flags.off", new Command { request_transition = "two" }));
            Assert.That(new Bus(store: store).Publish(signal_id: "t"), Is.False);
            Assert.That(new Bus(store: store).Publish(signal_id: "other"), Is.False);
            Assert.That(heard, Is.EqualTo(new[] { "less" }));
        }

        // The rules of the way in are asked inside of the way there. The answer is still that of the first signal.
        [Test]
        public void Signal_SaysYes_WhenTheWayInHasRulesToo() {
            (Store store, List<string> heard) = make(rule("t", "", new Command { request_transition = "two" }));
            store.FindNode(node_id: "two")!.rules.Add(rule("_on_enter_node", "", new Command { request_notify = "in" }));
            string scene = "";
            using var loader = new SceneLoader(store: store, load_scene: x => scene = x);
            Assert.That(new Bus(store: store).Publish(signal_id: "t"), Is.True);
            Assert.That(heard, Is.EqualTo(new[] { "in" }));
            Assert.That(scene, Is.EqualTo("Two"));
        }

        // Despawn needs Unity, so its text is read.
        [Test]
        public void Fall_AsksTheRulesFirst() {
            string text = File.ReadAllText(Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../Scripts/Triggers/Despawn.cs")));
            int asked = text.IndexOf("Publish(signal_id: \"sig_despawn\")", StringComparison.Ordinal), read = text.IndexOf("LoadScene(sceneName:", StringComparison.Ordinal);
            Assert.That(asked, Is.GreaterThan(0).And.LessThan(read));
            Assert.That(text, Does.Match(@"if \([^\n]*Publish\(signal_id: ""sig_despawn""\) != true\) \{\s*LoadScene\("));
        }

        [Test]
        public void Start_BeginsTheSnapshotInOnePlace() {
            string text = File.ReadAllText(Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../Scripts/Systems/GameSystem.cs")));
            Assert.That(text, Does.Contain("_store.BeginSnapshot(loaded: ").And.Not.Contain("new Snapshot {"));
        }

        // A signal with no condition makes no memory, also with a history that is long.
        [Test]
        public void Signal_MakesNoMemory() {
            (Store store, _) = make(rule("t", "", new Command()), rule("other", "flags.on", new Command { request_notify = "no" }));
            store.BeginSnapshot(loaded: null);
            for (int i = 0; i < 100; i++) {
                store.RecordHistoryEvent(kind: "clear", target_id: "one");
            }
            var bus = new Bus(store: store);
            bus.Publish(signal_id: "t");
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 100; i++) {
                bus.Publish(signal_id: "t");
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        static Rule rule(string trigger, string condition, Command command) {
            return new Rule { id = Guid.NewGuid().ToString(), trigger = trigger, condition = condition, command = command, once = false };
        }

        static (Store Store, List<string> Heard) make(params Rule[] rules) {
            var one = new Node { id = "one", kind = "level", scene = "One" };
            one.rules.AddRange(rules);
            var scenario = new Scenario { root = new Node { id = "group", kind = "world", children = { one, new Node { id = "two", kind = "level", scene = "Two" } } } };
            scenario.initial_state.current_node = "one";
            scenario.initial_state.flags["on"] = true;
            var store = new Store(scenario: scenario);
            var heard = new List<string>();
            store.NotifyRequested += heard.Add;
            return (store, heard);
        }
    }
}
