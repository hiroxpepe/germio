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
    /// The first values of one level, a number that comes from another one, and a signal that a rule sends later (TASK-130).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class LevelWordsTests {
        string _was_in = "";
        string _folder = "";

        // The Snapshot is written in the folder that the test is in.
        [SetUp]
        public void SetUp() {
            _was_in = Directory.GetCurrentDirectory();
            _folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "words_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.Combine(_folder, "StreamingAssets"));
            Directory.SetCurrentDirectory(_folder);
        }

        [TearDown]
        public void TearDown() {
            Directory.SetCurrentDirectory(_was_in);
            Directory.Delete(_folder, recursive: true);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The first values of one level.

        // The nearer values stand for the upper ones, on each way into the level.
        [TestCase("one", 3f, 10f, false), TestCase("two", 5f, 9f, true), TestCase("three", 3f, 9f, true)]
        public void Level_HasItsOwnFirstValues(string node, float need, float life, bool is_dark) {
            void look(Store store, string how) {
                State state = store.Scenario.initial_state;
                Assert.That((state.counters["need"], state.counters["life"], state.flags["dark"], state.inventory["key"]), Is.EqualTo((need, life, is_dark, node == "two" ? 1 : 0)), how);
            }
            look(begin(node, is_entered: false), "the game begins right there");
            Store title = begin("title", is_entered: false);
            title.Scenario.initial_state.counters["need"] = 77f;
            go(title, node);
            look(title, "a rule goes there");
            Store store = begin(node, is_entered: true);
            look(store, "the scene begins");
            store.Scenario.initial_state.counters["need"] = 88f;
            if (store.KeepValues()) { Storage.SaveSnapshot(snapshot: store.Snapshot!, slot: 0); }
            look(begin(node, is_entered: true), "the scene is read again");
            look(begin(node, is_entered: false), "the game was closed");
        }

        // What is kept stands over the values of a level.
        [Test]
        public void Level_DoesNotChangeWhatIsKept() {
            Store store = begin("title", is_entered: false);
            store.Scenario.keep.Add("counters.need");
            store.Scenario.initial_state.counters["need"] = 77f;
            go(store, "two");
            Assert.That(store.Scenario.initial_state.counters["need"], Is.EqualTo(77f));
        }

        [Test]
        public void Level_ValuesAreReadFromTheFile_AndNoneWithoutThem() {
            Node node = JsonConvert.DeserializeObject<Node>("{ \"id\": \"a\", \"initial_state\": { \"counters\": { \"need\": 5 }, \"flags\": { \"dark\": true } } }")!;
            Assert.That((node.initial_state!.counters["need"], node.initial_state.flags["dark"]), Is.EqualTo((5f, true)));
            Assert.That(JsonConvert.DeserializeObject<Node>("{ \"id\": \"a\" }")!.initial_state, Is.Null);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // A number that comes from another one.

        [TestCase("counters.time", 10f, CounterOp.Add, 1070f), TestCase("counters.time", 1f, CounterOp.Set, 7f), TestCase("counters.time", 2f, CounterOp.Sub, 986f)]
        [TestCase("inventory.key", 100f, CounterOp.Add, 1300f), TestCase("counters.nothing", 5f, CounterOp.Add, 1000f), TestCase("counters.score", 1f, CounterOp.Add, 2000f)]
        public void From_TakesTheNumberOfAnotherValue(string from, float delta, CounterOp op, float score) {
            Store store = begin("one", is_entered: false);
            State state = store.Scenario.initial_state;
            (state.counters["score"], state.counters["time"], state.inventory["key"]) = (1000f, 7f, 3);
            store.FindNode(node_id: "one")!.rules.Add(new Rule { id = "r", trigger = "t", once = false, command = new Command { update_counter = new UpdateCounter { key = "score", from = from, delta = delta, op = op } } });
            store.DispatchTrigger(trigger_id: "t");
            Assert.That(state.counters["score"], Is.EqualTo(score));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // A signal that a rule sends later.

        // A blow makes him safe for one second. The time stands still in a pause, since no time is given then.
        [Test]
        public void Later_IsSentWhenItsTimeIsOver() {
            Store store = begin("one", is_entered: false);
            State state = store.Scenario.initial_state;
            store.DispatchTrigger(trigger_id: "hit");
            store.DispatchTrigger(trigger_id: "hit");
            Assert.That((state.counters["life"], state.flags["safe"]), Is.EqualTo((9f, true)));
            for (int i = 0; i < 100; i++) { store.StepSignals(seconds: 0f); }
            store.StepSignals(seconds: 0.9f);
            Assert.That(state.flags["safe"], Is.True);
            store.StepSignals(seconds: 0.2f);
            Assert.That(state.flags["safe"], Is.False);
            store.DispatchTrigger(trigger_id: "hit");
            Assert.That(state.counters["life"], Is.EqualTo(8f));
        }

        // With no time it comes after all rules of the signal, and still inside of the same call.
        [Test]
        public void Later_WithNoTime_ComesAfterTheRulesOfTheSignal() {
            (Store store, List<string> heard) = listen("one");
            add(store, signal("a", "t", "next", 0f), notify("b", "t", "first"), notify("c", "next", "second"));
            store.DispatchTrigger(trigger_id: "t");
            Assert.That(heard, Is.EqualTo(new[] { "first", "second" }));
        }

        [Test]
        public void Later_GoesByTime_AndThenByWhoAskedFirst() {
            (Store store, List<string> heard) = listen("one");
            foreach ((string id, float after) in new[] { ("a", 2f), ("b", 1f), ("c", 2f), ("d", 0.5f), ("e", 9f) }) { add(store, signal(id, "t", id, after), notify(id + "_", id, id)); }
            store.DispatchTrigger(trigger_id: "t");
            store.StepSignals(seconds: 5f);
            Assert.That(heard, Is.EqualTo(new[] { "d", "b", "a", "c" }));
        }

        // What waits is of its scene.
        [TestCase("back"), TestCase("again")]
        public void Later_IsGoneWithItsScene(string how) {
            Store store = begin("one", is_entered: false);
            int heard = 0;
            store.DispatchTrigger(trigger_id: "hit");
            if (how == "back") { go(store, "one"); } else { store.BeginSnapshot(loaded: store.Snapshot, is_entered: true); }
            store.NotifyRequested += _ => heard++;
            add(store, notify("n", "safe_end", "x"));
            store.StepSignals(seconds: 9f);
            Assert.That(heard, Is.EqualTo(0));
        }

        // Nothing is sent when the signal has gone to another scene.
        [Test]
        public void Later_WithNoTime_IsNotSentWhenTheSceneIsLeft() {
            (Store store, List<string> heard) = listen("one");
            add(store, signal("a", "t", "next", 0f), new Rule { id = "b", trigger = "t", once = false, command = new Command { request_transition = "two" } });
            foreach (Node node in store.GetAllNodes()) { node.rules.Add(notify("c" + node.id, "next", node.id)); }
            var scenes = new List<string>();
            using var loader = new SceneLoader(store: store, load_scene: scenes.Add);
            Assert.That(store.DispatchTrigger(trigger_id: "t"), Is.True);
            Assert.That((heard.Count, scenes.Count), Is.EqualTo((0, 1)));
        }

        // The way to another scene may be in the signal that comes after. C# hears of it by the same call.
        [TestCase(0f), TestCase(1f)]
        public void Later_MayGoToAnotherScene(float after) {
            (Store store, _) = listen("one");
            add(store, signal("a", "t", "next", after), new Rule { id = "b", trigger = "next", once = false, command = new Command { request_transition = "two" } });
            var scenes = new List<string>();
            using var loader = new SceneLoader(store: store, load_scene: scenes.Add);
            Assert.That(store.DispatchTrigger(trigger_id: "t"), Is.EqualTo(after == 0f));
            store.StepSignals(seconds: 2f);
            Assert.That(scenes, Is.EqualTo(new[] { "Two" }));
        }

        // The way in to the next scene may ask for one too, also when that way was in a signal that came after.
        [TestCase(true), TestCase(false)]
        public void Later_OfTheWayIn_IsSentInTheNextNode(bool is_after) {
            (Store store, List<string> heard) = listen("one");
            add(store, signal("a", "t", "next", 0f), new Rule { id = "b", trigger = is_after ? "next" : "t", once = false, command = new Command { request_transition = "two" } });
            store.FindNode(node_id: "two")!.rules.AddRange(new[] { signal("in", "_on_enter_node", "ready", 0f), notify("n", "ready", "two is ready") });
            using var loader = new SceneLoader(store: store, load_scene: _ => { });
            store.DispatchTrigger(trigger_id: "t");
            Assert.That(heard, Is.EqualTo(new[] { "two is ready" }));
        }

        // Two signals that send one another do not stop the game, and what is asked for after it works as before.
        [Test]
        public void Later_ThatGoesRound_Stops() {
            (Store store, List<string> heard) = listen("one");
            add(store, signal("a", "t", "u", 0f), signal("b", "u", "t", 0f), notify("n", "u", "x"));
            store.DispatchTrigger(trigger_id: "t");
            Assert.That(heard, Has.Count.LessThanOrEqualTo(16).And.Not.Empty);
            heard.Clear();
            store.StepSignals(seconds: 1f);
            Assert.That(heard, Is.Empty);
        }

        [Test]
        public void NewWords_MakeNoMemory() {
            Store store = begin("one", is_entered: false);
            add(store, new Rule { id = "f", trigger = "from", once = false, command = new Command { update_counter = new UpdateCounter { key = "score", from = "counters.time", delta = 1f } } }, signal("s", "soon", "nothing", 0f));
            string[] all = { "hit", "from", "soon" };
            void play() {
                foreach (string one in all) { store.DispatchTrigger(trigger_id: one); }
                store.StepSignals(seconds: 0.4f);
            }
            for (int i = 0; i < 20; i++) { play(); }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 100; i++) { play(); }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The model and the checks.

        [Test]
        public void Command_IsReadCopiedAndTold() {
            Command command = JsonConvert.DeserializeObject<Command>("{ \"request_signal\": { \"id\": \"safe_end\", \"after\": 1.5 }, \"update_counter\": { \"key\": \"a\", \"from\": \"counters.b\", \"delta\": 2 } }")!;
            Command copy = command.DeepCopy();
            Assert.That((copy.request_signal!.id, copy.request_signal.after, copy.update_counter!.from), Is.EqualTo(("safe_end", 1.5f, "counters.b")));
            Assert.That(copy.request_signal, Is.Not.SameAs(command.request_signal));
            Assert.That(copy.ToLogString(), Does.Contain("request_signal={id='safe_end', after=1.5}").And.Contain("from='counters.b'"));
            Store store = made("one");
            store.FindNode(node_id: "one")!.rules.Add(new Rule { id = "x", trigger = "t", once = false, command = new Command { request_signal = new RequestSignal { id = "y" } } });
            Assert.That(Validator.Validate(scenario: store.Scenario).Where(x => x.Severity == ValidationLevel.Error), Is.Empty);
        }

        [TestCase("counters.time", 0f, "V041"), TestCase("time", 1f, "V042"), TestCase("flags.dark", 1f, "V042"), TestCase("counters.tame", 1f, "V043"), TestCase("counters.time", 1f, null)]
        public void Check_TellsOfAFromThatIsNotRight(string from, float delta, string? rule_id) {
            Store store = made("one");
            add(store, new Rule { id = "f", trigger = "t", condition = "flags.dark", command = new Command { update_counter = new UpdateCounter { key = "score", from = from, delta = delta } } });
            Assert.That(tellsOf(store, "V041", "V042", "V043"), Is.EqualTo(rule_id == null ? Array.Empty<string>() : new[] { rule_id }));
        }

        [TestCase("", 1f, "V044"), TestCase(" ", 1f, "V044"), TestCase("a", -1f, "V044"), TestCase("a", 0f, null), TestCase("a", 1f, null)]
        public void Check_TellsOfASignalThatIsNotRight(string id, float after, string? rule_id) {
            Store store = made("one");
            add(store, signal("s", "t", id, after));
            Assert.That(tellsOf(store, "V044"), Is.EqualTo(rule_id == null ? Array.Empty<string>() : new[] { rule_id }));
        }

        // A name in a condition may be there only in the level. A name that is kept has no use in a level.
        [Test]
        public void Check_KnowsTheValuesOfALevel() {
            Store store = made("two");
            store.FindNode(node_id: "two")!.initial_state!.counters["only_here"] = 1f;
            store.FindNode(node_id: "two")!.rules.Add(new Rule { id = "r", trigger = "t", condition = "counters.only_here > 0", command = new Command { request_notify = "x" } });
            store.FindNode(node_id: "one")!.rules.Add(new Rule { id = "r", trigger = "t", condition = "counters.only_here > 0", command = new Command { request_notify = "x" } });
            Assert.That(tellsOf(store, "V002", "V045"), Is.EqualTo(new[] { "V002" }));
            store.Scenario.keep.Add("counters.need");
            Assert.That(tellsOf(store, "V045"), Is.EqualTo(new[] { "V045" }));
        }

        // This one needs Unity, so its text is read. A fault in the file is told when the game begins in the editor.
        [Test]
        public void Unity_StepsTheSignals_AndTellsOfFaults() {
            string text = File.ReadAllText(Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../Scripts/Systems/GameSystem.cs")));
            Assert.That(text, Does.Contain("_store.StepSignals(seconds: Time.deltaTime);").And.Contain("node_id: resolved").And.Match(@"#if UNITY_EDITOR\s+tellFaults\(\);\s+#endif"));
            Assert.That(text, Does.Contain("using ValidationLevel = Germio.Core.ValidationLevel;"), "Unity has a ValidationLevel of its own, so the name alone is an error there");
        }

        static string[] tellsOf(Store store, params string[] rule_ids) => Validator.Validate(scenario: store.Scenario).Select(x => x.RuleID).Where(rule_ids.Contains).ToArray();

        static Rule notify(string id, string trigger, string word) => new Rule { id = id, trigger = trigger, once = false, command = new Command { request_notify = word } };

        static Rule signal(string id, string trigger, string to, float after) => new Rule { id = id, trigger = trigger, once = false, command = new Command { request_signal = new RequestSignal { id = to, after = after } } };

        static void add(Store store, params Rule[] rules) => store.FindNode(node_id: "one")!.rules.AddRange(rules);

        static (Store, List<string>) listen(string node) {
            Store store = begin(node, is_entered: false);
            var heard = new List<string>();
            store.NotifyRequested += heard.Add;
            return (store, heard);
        }

        static void go(Store store, string to) {
            using var loader = new SceneLoader(store: store, load_scene: _ => { });
            store.RequestTransition(target_id: to);
        }

        // One scene, as GameSystem begins it.
        static Store begin(string node, bool is_entered) {
            Store store = made(node);
            store.BeginSnapshot(loaded: Storage.LoadSnapshotAsync(slot: 0).Result, is_entered: is_entered, node_id: node);
            store.Scenario.initial_state.current_node = node;
            return store;
        }

        static Store made(string node) {
            var scenario = new Scenario { root = new Node { id = "root", name = "Root", kind = "world", children = {
                new Node { id = "title", name = "Title", kind = "title", scene = "Title", rules = { new Rule { id = "go", trigger = "x", once = false, command = new Command { request_transition = "one" } } } },
                new Node { id = "one", name = "One", kind = "level", scene = "One", rules = {
                    new Rule { id = "hit", trigger = "hit", condition = "!flags.safe", once = false, command = new Command { set_flag = new SetFlag { key = "safe", value = true }, update_counter = new UpdateCounter { key = "life", delta = -1f }, request_signal = new RequestSignal { id = "safe_end", after = 1f } } },
                    new Rule { id = "safe_end", trigger = "safe_end", once = false, command = new Command { set_flag = new SetFlag { key = "safe", value = false } } } } },
                new Node { id = "dark", name = "Dark", kind = "world", initial_state = new State { flags = { ["dark"] = true }, counters = { ["life"] = 9f } }, children = {
                    new Node { id = "two", name = "Two", kind = "level", scene = "Two", initial_state = new State { counters = { ["need"] = 5f }, inventory = { ["key"] = 1 } }, next = { new Next { id = "three", condition = "flags.safe" } } },
                    new Node { id = "three", name = "Three", kind = "level", scene = "Three", next = { new Next { id = "two", condition = "flags.safe" } } } } } } } };
            State state = scenario.initial_state;
            state.current_node = node;
            (state.flags["dark"], state.flags["safe"], state.inventory["key"]) = (false, false, 0);
            (state.counters["need"], state.counters["life"], state.counters["score"], state.counters["time"]) = (3f, 10f, 0f, 7f);
            return new Store(scenario: scenario);
        }
    }
}
