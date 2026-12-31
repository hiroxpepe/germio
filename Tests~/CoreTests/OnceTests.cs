// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using NUnit.Framework;
using Germio.Core;
using Germio.Model;
using Germio.Systems;

namespace Germio.Tests.Core {
    /// <summary>
    /// A rule with `once` fires one time from the start of a scene to its end, as long as the values that it changed (TASK-129).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class OnceTests {
        string _was_in = "";
        string _folder = "";

        // The Snapshot is written in the folder that the test is in.
        [SetUp]
        public void SetUp() {
            _was_in = Directory.GetCurrentDirectory();
            _folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "once_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.Combine(_folder, "StreamingAssets"));
            Directory.SetCurrentDirectory(_folder);
        }

        [TearDown]
        public void TearDown() {
            Directory.SetCurrentDirectory(_was_in);
            Directory.Delete(_folder, recursive: true);
        }

        // The door of a level: it is open after the signal, in each play of the level, and the signal counts one time in each.
        [TestCase("again", false), TestCase("again", true), TestCase("back", false), TestCase("back", true), TestCase("start", false), TestCase("start", true)]
        public void Door_OpensInEachPlay(string how, bool keeps) {
            Store store = begin("one", keeps);
            for (int play = 0; play < 3; play++) {
                Assert.That(store.Scenario.initial_state.flags["open"], Is.False, $"play {play}");
                store.DispatchTrigger(trigger_id: "key");
                store.DispatchTrigger(trigger_id: "key");
                Assert.That(store.Scenario.initial_state.flags["open"], Is.True, $"play {play}");
                Assert.That(store.Scenario.initial_state.counters["turns"], Is.EqualTo(1f), $"play {play}");
                store = leave(store, how, keeps);
            }
        }

        // What is to be there one time in the whole game has a flag in `keep`. A new game takes the flag away.
        [Test]
        public void Box_IsThereOnceInAGame() {
            Store store = begin("one");
            var heard = new List<int>();
            foreach (string how in new[] { "again", "back", "start", "new game", "again" }) {
                int before = store.Scenario.initial_state.inventory["gem"];
                store.DispatchTrigger(trigger_id: "box");
                store.DispatchTrigger(trigger_id: "box");
                heard.Add(store.Scenario.initial_state.inventory["gem"] - before);
                store = leave(store, how, keeps: true);
            }
            Assert.That(heard, Is.EqualTo(new[] { 1, 0, 0, 0, 1 }));
        }

        // Two rules are two rules, also when they have the same id, or none.
        [TestCase("same"), TestCase("")]
        public void Rules_WithTheSameId_EachFire(string id) {
            Store store = begin("one");
            var heard = new List<string>();
            store.NotifyRequested += heard.Add;
            store.FindNode(node_id: "one")!.rules.Add(notify(id, "one"));
            store.FindNode(node_id: "two")!.rules.Add(notify(id, "two"));
            store.DispatchTrigger(trigger_id: "t");
            store.Scenario.initial_state.current_node = "two";
            store.DispatchTrigger(trigger_id: "t");
            store.DispatchTrigger(trigger_id: "t");
            Assert.That(heard, Is.EqualTo(new[] { "one", "two" }));
        }

        // The command of a rule may send the same signal again.
        [Test]
        public void Rule_ThatSendsItsOwnSignal_FiresOnce() {
            Store store = begin("one");
            int heard = 0;
            store.NotifyRequested += _ => { if (++heard < 9) { store.DispatchTrigger(trigger_id: "t"); } };
            store.FindNode(node_id: "one")!.rules.Add(notify("a", "call"));
            store.DispatchTrigger(trigger_id: "t");
            Assert.That(heard, Is.EqualTo(1));
        }

        [Test]
        public void Rule_WhoseConditionSaidNo_StillFires() {
            Store store = begin("one");
            int heard = 0;
            store.NotifyRequested += _ => heard++;
            Rule rule = notify("a", "call");
            rule.condition = "flags.open";
            store.FindNode(node_id: "one")!.rules.Add(rule);
            foreach (string signal in new[] { "t", "key", "t", "t" }) { store.DispatchTrigger(trigger_id: signal); }
            Assert.That(heard, Is.EqualTo(1));
        }

        // The history holds 1000 things. A rule does not fire again when more than that came after it.
        [Test]
        public void Rule_FiresOnce_AlsoWithALongHistory() {
            Store store = begin("one");
            store.DispatchTrigger(trigger_id: "key");
            for (int i = 0; i < 1500; i++) { store.RecordHistoryEvent(kind: "hit", target_id: "wall"); }
            store.DispatchTrigger(trigger_id: "key");
            Assert.That(store.Scenario.initial_state.counters["turns"], Is.EqualTo(1f));
            Assert.That(store.Snapshot!.history.entries, Has.Count.EqualTo(1000));
        }

        // Ways in that go round for ever stop, also when a rule with `once` is all that they have.
        [Test]
        public void WaysIn_ThatGoRound_Stop() {
            Store store = begin("one");
            store.FindNode(node_id: "one")!.rules.Add(new Rule { id = "a", trigger = "_on_enter_node", command = new Command { request_transition = "two" } });
            store.FindNode(node_id: "two")!.rules.Add(new Rule { id = "b", trigger = "_on_enter_node", command = new Command { request_transition = "one" } });
            var scenes = new List<string>();
            using var loader = new SceneLoader(store: store, load_scene: scenes.Add);
            store.RequestTransition(target_id: "two");
            Assert.That(scenes, Has.Count.EqualTo(1));
        }

        [Test]
        public void Rule_ThatHasFired_MakesNoMemory() {
            Store store = begin("one");
            for (int i = 0; i < 10; i++) { store.DispatchTrigger(trigger_id: "key"); }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 100; i++) { store.DispatchTrigger(trigger_id: "key"); }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        // "Help after 5 falls" has to work in a game that keeps nothing too.
        [TestCase(false), TestCase(true)]
        public void History_StaysWhenTheSceneIsReadAgain(bool keeps) {
            Store store = begin("one", keeps);
            for (int i = 0; i < 5; i++) {
                store.DispatchTrigger(trigger_id: "fall");
                store = leave(store, "again", keeps);
            }
            Assert.That(Evaluator.Evaluate(condition: "history.count(kind=node_fail, target_id=one) >= 5", state: new State(), history: store.Snapshot!.history), Is.True);
            Assert.That(store.KeepValues(), Is.EqualTo(keeps), "nothing is new, so nothing has to be written");
        }

        [Test]
        public void Reset_TakesTheHistoryAway_AndNothingBesides() {
            Store store = begin("one");
            store.DispatchTrigger(trigger_id: "fall");
            store.DispatchTrigger(trigger_id: "key");
            store.FindNode(node_id: "one")!.rules.Add(new Rule { id = "new", trigger = "t", once = false, command = new Command { reset_history = true } });
            store.DispatchTrigger(trigger_id: "t");
            Assert.That(store.Snapshot!.history.entries, Is.Empty);
            Assert.That(store.Scenario.initial_state.flags["open"], Is.True);
            Assert.That(store.Scenario.initial_state.counters["turns"], Is.EqualTo(1f));
            store.DispatchTrigger(trigger_id: "key");
            Assert.That(store.Scenario.initial_state.counters["turns"], Is.EqualTo(1f));
            Assert.That(leave(store, "again", keeps: false).Snapshot!.history.entries, Is.Empty);
        }

        [Test]
        public void Reset_ComesBeforeWhatTheSameCommandWritesDown() {
            Store store = begin("one");
            store.DispatchTrigger(trigger_id: "fall");
            Executor.Execute(command: new Command { reset_history = true, record_event = new RecordEvent { kind = "new_game", target_id = "one" } }, store: store);
            Assert.That(store.Snapshot!.history.entries.Select(x => x.kind), Is.EqualTo(new[] { "new_game" }));
            Assert.DoesNotThrow(() => Executor.Execute(command: new Command { reset_history = true }, store: new Store(scenario: new Scenario())));
        }

        [Test]
        public void Reset_IsReadCopiedAndTold() {
            Command command = JsonConvert.DeserializeObject<Command>("{ \"reset_history\": true }")!;
            Assert.That(command.DeepCopy().reset_history, Is.True);
            Assert.That(command.ToLogString(), Is.EqualTo("reset_history=True"));
            Assert.That(JsonConvert.DeserializeObject<Command>("{}")!.reset_history, Is.False);
            Scenario scenario = made("one", keeps: true).Scenario;
            scenario.root.children[0].rules.Add(new Rule { id = "new", trigger = "t", once = false, command = command });
            Assert.That(Validator.Validate(scenario: scenario).Where(x => x.RuleID == "V010"), Is.Empty);
        }

        static Rule notify(string id, string word) => new Rule { id = id, trigger = "t", command = new Command { request_notify = word } };

        // The ways out of a scene, as GameSystem and the player go them.
        static Store leave(Store store, string how, bool keeps) {
            bool is_entered = how != "start";
            if (how == "again") {
                if (store.KeepValues()) { Storage.SaveSnapshot(snapshot: store.Snapshot!, slot: 0); }
            } else {
                using (var loader = new SceneLoader(store: store, load_scene: _ => { })) { store.RequestTransition(target_id: "two"); }
                store = begin("two", keeps, is_entered: true);
                if (how == "new game") { store.DispatchTrigger(trigger_id: "new game"); }
                using (var loader = new SceneLoader(store: store, load_scene: _ => { })) { store.RequestTransition(target_id: "one"); }
            }
            return begin("one", keeps, is_entered);
        }

        // One scene, as GameSystem begins it.
        static Store begin(string node, bool keeps = true, bool is_entered = false) {
            Store store = made(node, keeps);
            store.BeginSnapshot(loaded: Storage.LoadSnapshotAsync(slot: 0).Result, is_entered: is_entered);
            return store;
        }

        static Store made(string node, bool keeps) {
            var scenario = new Scenario { root = new Node { id = "group", kind = "world", children = {
                new Node { id = "one", kind = "level", scene = "One", rules = {
                    new Rule { id = "turn", trigger = "key", once = true, command = new Command { set_flag = new SetFlag { key = "open", value = true }, update_counter = new UpdateCounter { key = "turns", delta = 1f, op = CounterOp.Add } } },
                    new Rule { id = "box", trigger = "box", condition = "!flags.box_open", once = true, command = new Command { set_flag = new SetFlag { key = "box_open", value = true }, update_inventory = new UpdateInventory { key = "gem", delta = 1 } } },
                    new Rule { id = "fall", trigger = "fall", once = false, command = new Command { record_event = new RecordEvent { kind = "node_fail", target_id = "one" } } } } },
                new Node { id = "two", kind = "title", scene = "Two", rules = {
                    new Rule { id = "new", trigger = "new game", once = false, command = new Command { reset_flags = true, reset_inventory = true } } } } } } };
            scenario.initial_state.current_node = node;
            scenario.initial_state.flags["open"] = false;
            scenario.initial_state.flags["box_open"] = false;
            scenario.initial_state.counters["turns"] = 0f;
            scenario.initial_state.inventory["gem"] = 0;
            if (keeps) { scenario.keep.AddRange(new[] { "flags.box_open", "inventory.gem" }); }
            return new Store(scenario: scenario);
        }
    }
}
