// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Germio.Core;
using Germio.Model;
using Germio.Systems;

namespace Germio.Tests.Core {
    /// <summary>
    /// A rule of a node works in all nodes under it, and one signal goes to one scene at most (TASK-126).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class ParentRulesTests {
        [Test]
        public void Rules_OfTheNodeComeFirst_ThenThoseOfItsParents() {
            (Store store, List<string> heard) = make();
            add(store, "root", notify("c", "root"));
            add(store, "world", notify("b", "world"));
            add(store, "one", notify("a", "own"));
            store.DispatchTrigger(trigger_id: "t");
            Assert.That(heard, Is.EqualTo(new[] { "own", "world", "root" }));
        }

        [Test]
        public void Rules_OfANodeBesideIt_AreNotAsked() {
            (Store store, List<string> heard) = make();
            add(store, "two", notify("a", "two"));
            add(store, "other_world", notify("b", "other"));
            store.DispatchTrigger(trigger_id: "t");
            Assert.That(heard, Is.Empty);
        }

        // The nearer rule stands for the one above it with the same id, also when its condition says no.
        [TestCase("", new[] { "own" }), TestCase("flags.off", new string[0])]
        public void Rule_WithTheIdOfAParentRule_StandsForIt(string condition, string[] expected) {
            (Store store, List<string> heard) = make();
            add(store, "root", notify("same", "root"));
            Rule own = notify("same", "own");
            own.condition = condition;
            add(store, "one", own);
            store.DispatchTrigger(trigger_id: "t");
            Assert.That(heard, Is.EqualTo(expected));
        }

        [Test]
        public void Rules_WithNoId_AllWork() {
            (Store store, List<string> heard) = make();
            add(store, "root", notify("", "root"));
            add(store, "one", notify("", "own"));
            store.DispatchTrigger(trigger_id: "t");
            Assert.That(heard, Is.EqualTo(new[] { "own", "root" }));
        }

        [Test]
        public void Rule_ThatFiresOnce_FiresOnceForAllNodesUnderIt() {
            (Store store, List<string> heard) = make();
            store.BeginSnapshot(loaded: null);
            Rule rule = notify("once", "root");
            rule.once = true;
            add(store, "root", rule);
            store.DispatchTrigger(trigger_id: "t");
            store.Scenario.initial_state.current_node = "two";
            store.DispatchTrigger(trigger_id: "t");
            Assert.That(heard, Is.EqualTo(new[] { "root" }));
        }

        [Test]
        public void Rule_OfAParent_IsAskedOnTheWayInToEachNode() {
            (Store store, List<string> heard) = make();
            add(store, "world", new Rule { id = "in", trigger = "_on_enter_node", once = false, command = new Command { request_notify = "in" } });
            using var loader = new SceneLoader(store: store, load_scene: _ => { });
            store.RequestTransition(target_id: "two");
            store.RequestTransition(target_id: "three");
            Assert.That(heard, Is.EqualTo(new[] { "in" }));
        }

        [Test]
        public void Signal_GoesToOneSceneOnly_TheFirst() {
            (Store store, List<string> heard) = make();
            add(store, "one", go("a", "two"));
            add(store, "world", go("b", "three"));
            var scenes = new List<string>();
            using var loader = new SceneLoader(store: store, load_scene: scenes.Add);
            Assert.That(store.DispatchTrigger(trigger_id: "t"), Is.True);
            Assert.That(scenes, Is.EqualTo(new[] { "Two" }));
            Assert.That(store.Scenario.initial_state.current_node, Is.EqualTo("two"));
        }

        // A way to a node that has no scene is no way, so the next one is taken.
        [TestCase("nothing"), TestCase("other_world")]
        public void Signal_TakesTheNextWay_WhenTheFirstHasNoScene(string to) {
            (Store store, _) = make();
            add(store, "one", go("a", to), go("b", "two"));
            var scenes = new List<string>();
            using var loader = new SceneLoader(store: store, load_scene: scenes.Add);
            store.DispatchTrigger(trigger_id: "t");
            Assert.That(scenes, Is.EqualTo(new[] { "Two" }));
        }

        // All rules of the signal have done their part before the way is gone, so what they change goes with it.
        [Test]
        public void Signal_GoesAfterAllItsRules() {
            (Store store, List<string> heard) = make();
            store.Scenario.keep.Add("counters.coin");
            store.BeginSnapshot(loaded: null);
            add(store, "one", go("a", "two"));
            add(store, "world", new Rule { id = "b", trigger = "t", once = false, command = new Command { update_counter = new UpdateCounter { key = "coin", delta = 1f }, request_notify = "coin" } });
            string at = "";
            store.NotifyRequested += _ => at = store.Scenario.initial_state.current_node;
            float coin = -1f;
            using var loader = new SceneLoader(store: store, load_scene: _ => coin = store.Snapshot!.state.counters["coin"]);
            store.DispatchTrigger(trigger_id: "t");
            Assert.That(coin, Is.EqualTo(1f));
            Assert.That(at, Is.EqualTo("one"));
        }

        // A listener of a notify may send a signal of its own. The first way is still the one.
        [Test]
        public void Signal_InsideOfASignal_GoesToOneSceneToo() {
            (Store store, List<string> heard) = make();
            add(store, "one", go("a", "two"), notify("b", "call"), new Rule { id = "c", trigger = "u", once = false, command = new Command { request_transition = "three", request_notify = "in" } }, notify("d", "end"));
            store.NotifyRequested += x => { if (x == "call") { store.DispatchTrigger(trigger_id: "u"); } };
            var scenes = new List<string>();
            using var loader = new SceneLoader(store: store, load_scene: scenes.Add);
            store.DispatchTrigger(trigger_id: "t");
            Assert.That(scenes, Is.EqualTo(new[] { "Two" }));
            Assert.That(heard, Is.EqualTo(new[] { "call", "in", "end" }));
        }

        // A rule of the way in may send on. Only the scene at the end is read.
        [Test]
        public void WayIn_ThatGoesOn_ReadsOnlyTheLastScene() {
            (Store store, _) = make();
            add(store, "two", new Rule { id = "on", trigger = "_on_enter_node", once = false, command = new Command { request_transition = "three" } });
            var scenes = new List<string>();
            using var loader = new SceneLoader(store: store, load_scene: scenes.Add);
            store.RequestTransition(target_id: "two");
            Assert.That(scenes, Is.EqualTo(new[] { "Three" }));
        }

        [Test]
        public void WayIn_ThatGoesRoundForEver_Stops() {
            (Store store, _) = make();
            add(store, "two", new Rule { id = "on", trigger = "_on_enter_node", once = false, command = new Command { request_transition = "three" } });
            add(store, "three", new Rule { id = "back", trigger = "_on_enter_node", once = false, command = new Command { request_transition = "two" } });
            var scenes = new List<string>();
            using var loader = new SceneLoader(store: store, load_scene: scenes.Add);
            store.RequestTransition(target_id: "two");
            Assert.That(scenes, Has.Count.EqualTo(1));
        }

        // A fault in a listener does not leave the store in the middle of a signal.
        [Test]
        public void Signal_AfterAFault_GoesAgain() {
            (Store store, _) = make();
            add(store, "one", notify("a", "fault"), new Rule { id = "b", trigger = "u", once = false, command = new Command { request_transition = "two" } });
            store.NotifyRequested += x => { if (x == "fault") { throw new InvalidOperationException(); } };
            var scenes = new List<string>();
            using var loader = new SceneLoader(store: store, load_scene: scenes.Add);
            Assert.Throws<InvalidOperationException>(() => store.DispatchTrigger(trigger_id: "t"));
            store.DispatchTrigger(trigger_id: "u");
            Assert.That(scenes, Is.EqualTo(new[] { "Two" }));
        }

        [Test]
        public void Signal_MakesNoMemory() {
            (Store store, _) = make();
            foreach (string at in new[] { "root", "world", "one" }) { add(store, at, notify(at, "x"), notify("same", "x")); }
            foreach (Node node in store.GetAllNodes()) { foreach (Rule rule in node.rules) { rule.command = new Command(); } }
            for (int i = 0; i < 10; i++) { store.DispatchTrigger(trigger_id: "t"); }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 100; i++) { store.DispatchTrigger(trigger_id: "t"); }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        [TestCase("world", false), TestCase("other_world", true)]
        public void Check_DoesNotCallANodeADeadEnd_WhenAParentHasRules(string at, bool is_told) {
            (Store store, _) = make();
            add(store, at, notify("a", "x"));
            Assert.That(Validator.Validate(scenario: store.Scenario).Any(x => x.RuleID == "V011" && x.Message.Contains("'one'")), Is.EqualTo(is_told));
        }

        static Rule notify(string id, string text) {
            return new Rule { id = id, trigger = "t", once = false, command = new Command { request_notify = text } };
        }

        static Rule go(string id, string to) {
            return new Rule { id = id, trigger = "t", once = false, command = new Command { request_transition = to } };
        }

        static void add(Store store, string node, params Rule[] rules) {
            store.FindNode(node_id: node)!.rules.AddRange(rules);
        }

        static (Store Store, List<string> Heard) make() {
            var scenario = new Scenario { root = new Node { id = "root", kind = "world", children = {
                new Node { id = "world", kind = "world", children = { new Node { id = "one", kind = "level", scene = "One" }, new Node { id = "two", kind = "level", scene = "Two" } } },
                new Node { id = "other_world", kind = "world", children = { new Node { id = "three", kind = "level", scene = "Three" } } } } } };
            scenario.initial_state.current_node = "one";
            var store = new Store(scenario: scenario);
            var heard = new List<string>();
            store.NotifyRequested += heard.Add;
            return (store, heard);
        }
    }
}
