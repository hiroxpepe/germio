// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Germio.Core;
using Germio.Model;
using Germio.Systems;

namespace Germio.Tests.Core {
    /// <summary>
    /// The values that `keep` names go from scene to scene. All others begin again with each scene (TASK-125).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class KeptValuesTests {
        string _was_in = "";
        string _folder = "";

        // The Snapshot is written in the folder that the test is in.
        [SetUp]
        public void SetUp() {
            _was_in = Directory.GetCurrentDirectory();
            _folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "kept_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.Combine(_folder, "StreamingAssets"));
            Directory.SetCurrentDirectory(_folder);
        }

        [TearDown]
        public void TearDown() {
            Directory.SetCurrentDirectory(_was_in);
            Directory.Delete(_folder, recursive: true);
        }

        [Test]
        public void NextScene_HasOnlyWhatIsKept() {
            Store first = begin("one");
            change(first);
            go(first, "two");
            State state = begin("two", is_entered: true).Scenario.initial_state;
            Assert.That(state.counters["coin"], Is.EqualTo(5f));
            Assert.That(state.flags["key_found"], Is.True);
            Assert.That(state.inventory["key"], Is.EqualTo(2));
            Assert.That(state.persistence["name"], Is.EqualTo("cat"));
            Assert.That(state.counters["time"], Is.EqualTo(60f));
            Assert.That(state.flags["goal"], Is.False);
        }

        [Test]
        public void NextStart_HasOnlyWhatIsKept() {
            Store first = begin("one");
            change(first);
            go(first, "two");
            State state = begin("one").Scenario.initial_state;
            Assert.That(state.counters["coin"], Is.EqualTo(5f));
            Assert.That(state.counters["time"], Is.EqualTo(60f));
            Assert.That(state.flags["goal"], Is.False);
        }

        // What a rule of the way in puts there is there in the scene, also when it is not kept.
        [Test]
        public void WayIn_SetsValuesOfTheScene() {
            Store first = begin("one");
            first.FindNode(node_id: "two")!.rules.Add(new Rule { id = "in", trigger = "_on_enter_node", once = false,
                command = new Command { update_counter = new UpdateCounter { key = "time", delta = 30f, op = CounterOp.Set } } });
            go(first, "two");
            Assert.That(begin("two", is_entered: true).Scenario.initial_state.counters["time"], Is.EqualTo(30f));
            Assert.That(begin("two").Scenario.initial_state.counters["time"], Is.EqualTo(60f));
        }

        // The rules of the way in see the values with which the scene begins, and not those of the scene before.
        [Test]
        public void WayIn_SeesTheValuesOfTheNewScene() {
            Store first = begin("one");
            change(first);
            var heard = new List<string>();
            first.NotifyRequested += heard.Add;
            foreach (string one in new[] { "flags.goal", "flags.key_found", "counters.coin == 5", "counters.time == 60" }) {
                first.FindNode(node_id: "two")!.rules.Add(new Rule { id = one, trigger = "_on_enter_node", condition = one, once = false, command = new Command { request_notify = one } });
            }
            go(first, "two");
            Assert.That(heard, Is.EqualTo(new[] { "flags.key_found", "counters.coin == 5", "counters.time == 60" }));
        }

        [Test]
        public void Reset_TakesAwayWhatIsKept() {
            Store first = begin("one");
            change(first);
            first.FindNode(node_id: "two")!.rules.Add(new Rule { id = "in", trigger = "_on_enter_node", once = false, command = new Command { reset_counters = true, reset_flags = true } });
            go(first, "two");
            foreach (bool is_entered in new[] { true, false }) {
                State state = begin("two", is_entered: is_entered).Scenario.initial_state;
                Assert.That(state.counters.GetValueOrDefault("coin"), Is.EqualTo(0f));
                Assert.That(state.flags.GetValueOrDefault("key_found"), Is.False);
            }
        }

        [Test]
        public void Again_KeepsAndBeginsTheRestAnew() {
            Store first = begin("one");
            change(first);
            Assert.That(first.KeepValues(), Is.True);
            Storage.SaveSnapshot(snapshot: first.Snapshot!, slot: 0);
            State state = begin("one", is_entered: true).Scenario.initial_state;
            Assert.That(state.counters["coin"], Is.EqualTo(5f));
            Assert.That(state.counters["time"], Is.EqualTo(60f));
        }

        // A game that keeps nothing writes nothing more than before.
        [Test]
        public void Again_SaysNo_WhenNothingIsKept() {
            Store store = begin("one");
            store.Scenario.keep.Clear();
            Assert.That(store.KeepValues(), Is.False);
        }

        // A game that is out gets a new value to keep. The file of a player does not have it yet.
        [Test]
        public void OldFile_GetsTheFirstValueOfANewName() {
            Store store = made("one");
            store.BeginSnapshot(loaded: new Snapshot());
            Assert.That(store.Scenario.initial_state.counters["coin"], Is.EqualTo(3f));
            Assert.That(store.Scenario.initial_state.counters["time"], Is.EqualTo(60f));
        }

        // A file of before may have values that no one keeps.
        [Test]
        public void OldFile_GivesNothingThatIsNotKept() {
            Store store = made("one");
            var read = new Snapshot();
            read.state.flags["goal"] = true;
            read.state.flags["is_beat"] = true;
            read.history.entries.Add(new HistoryEntry { kind = "clear", target_id = "one" });
            store.BeginSnapshot(loaded: read);
            Assert.That(store.Scenario.initial_state.flags["goal"], Is.False);
            Assert.That(store.Scenario.initial_state.flags.ContainsKey("is_beat"), Is.False);
            Assert.That(store.Snapshot!.history.entries, Has.Count.EqualTo(1));
        }

        [Test]
        public void Keep_IsReadFromTheFile_AndEmptyWithoutIt() {
            Assert.That(Newtonsoft.Json.JsonConvert.DeserializeObject<Scenario>("{ \"keep\": [\"counters.coin\"] }")!.keep, Is.EqualTo(new[] { "counters.coin" }));
            Assert.That(Newtonsoft.Json.JsonConvert.DeserializeObject<Scenario>("{}")!.keep, Is.Empty);
        }

        [TestCase("coin", "V038"), TestCase("coins.coin", "V038"), TestCase("counters.", "V038"), TestCase("", "V038"), TestCase("counters.a.b", "V038"), TestCase("counters.coim", "V039")]
        public void Check_TellsOfANameThatIsNotRight(string name, string rule_id) {
            Store store = made("one");
            store.Scenario.keep.Add(name);
            ValidationResult one = Validator.Validate(scenario: store.Scenario).Single(x => x.RuleID is "V038" or "V039");
            Assert.That(one.RuleID, Is.EqualTo(rule_id));
            Assert.That(one.Severity, Is.EqualTo(rule_id == "V038" ? ValidationLevel.Error : ValidationLevel.Warning));
        }

        [Test]
        public void Check_SaysNothing_WhenAllNamesAreThere() {
            Assert.That(Validator.Validate(scenario: made("one").Scenario).Where(x => x.RuleID is "V038" or "V039"), Is.Empty);
        }

        // These two need Unity, so their text is read.
        [Test]
        public void Fall_GoesByTheOneWayThatKeeps() {
            string folder = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../Scripts"));
            Assert.That(File.ReadAllText(Path.Combine(folder, "Triggers/Despawn.cs")), Does.Contain("_game_system.ReadSceneAgain();").And.Not.Contain("LoadScene("));
            Assert.That(File.ReadAllText(Path.Combine(folder, "Systems/GameSystem.cs")), Does.Match(@"void ReadSceneAgain\(\) \{\s*KeepNow\(\);").And.Match(@"public void KeepNow\(\) \{\s*if \(_store\.KeepValues\(\)\) \{ Storage\.SaveSnapshot\(").And.Contain("is_entered: "));
        }

        static void change(Store store) {
            State state = store.Scenario.initial_state;
            state.counters["coin"] = 5f;
            state.counters["time"] = 1f;
            state.flags["goal"] = true;
            state.flags["key_found"] = true;
            state.inventory["key"] = 2;
            state.persistence["name"] = "cat";
        }

        static void go(Store store, string to) {
            using var loader = new SceneLoader(store: store, load_scene: _ => { });
            store.RequestTransition(target_id: to);
        }

        // One scene, as GameSystem begins it.
        static Store begin(string node, bool is_entered = false) {
            Store store = made(node);
            store.BeginSnapshot(loaded: Storage.LoadSnapshotAsync(slot: 0).Result, is_entered: is_entered);
            return store;
        }

        static Store made(string node) {
            var scenario = new Scenario { root = new Node { id = "group", kind = "world", children = {
                new Node { id = "one", kind = "level", scene = "One" }, new Node { id = "two", kind = "level", scene = "Two" } } } };
            scenario.initial_state.current_node = node;
            scenario.initial_state.counters["coin"] = 3f;
            scenario.initial_state.counters["time"] = 60f;
            scenario.initial_state.flags["goal"] = false;
            scenario.initial_state.flags["key_found"] = false;
            scenario.initial_state.inventory["key"] = 0;
            scenario.initial_state.persistence["name"] = "";
            scenario.keep.AddRange(new[] { "counters.coin", "flags.key_found", "inventory.key", "persistence.name" });
            return new Store(scenario: scenario);
        }
    }
}
