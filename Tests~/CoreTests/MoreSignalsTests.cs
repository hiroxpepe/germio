// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Germio.Core;
using Germio.Model;

namespace Germio.Tests.Core {
    /// <summary>
    /// The signals that Germio sends by itself, and the words of single games, which stand in one place (TASK-128).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class MoreSignalsTests {
        static readonly string SCRIPTS = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../Scripts"));

        // 60 frames of a second are one second, also when the numbers do not add up to it to the last bit.
        [TestCase(1f / 60f, 600, 10), TestCase(1f / 30f, 300, 10), TestCase(0.4f, 5, 2), TestCase(0f, 100, 0), TestCase(2.5f, 2, 5), TestCase(-1f, 5, 0)]
        public void Second_IsToldOnceForEach(float step, int frames, int expected) {
            var clock = new EverySecond();
            int told = 0;
            for (int i = 0; i < frames; i++) { told += clock.Add(delta: step); }
            Assert.That(told, Is.EqualTo(expected).Within(step is > 0f and < 0.1f ? 1 : 0));
        }

        // An hour of frames does not run away from the hour.
        [Test]
        public void Second_IsRightAfterAnHour() {
            var clock = new EverySecond();
            int told = 0;
            for (int i = 0; i < 216000; i++) { told += clock.Add(delta: 1f / 60f); }
            Assert.That(told, Is.EqualTo(3600).Within(1));
        }

        // What this is for: a time that runs out, with no code of the game.
        [Test]
        public void Time_RunsOut_ByJSONOnly() {
            var one = new Node { id = "one", kind = "level", scene = "One", next = { new Next { id = "two", condition = "counters.time <= 0" } } };
            one.rules.Add(new Rule { id = "tick", trigger = "_on_every_second", once = false, command = new Command { update_counter = new UpdateCounter { key = "time", delta = 1f, op = CounterOp.Sub } } });
            var scenario = new Scenario { root = new Node { id = "root", kind = "world", children = { one, new Node { id = "two", kind = "ending", scene = "Two" } } } };
            scenario.initial_state.current_node = "one";
            scenario.initial_state.counters["time"] = 3f;
            var store = new Store(scenario: scenario);
            var gone = new List<string>();
            store.TransitionRequested += gone.Add;
            store.DispatchTrigger(trigger_id: "_on_every_second");
            store.DispatchTrigger(trigger_id: "_on_every_second");
            Assert.That(gone, Is.Empty);
            store.DispatchTrigger(trigger_id: "_on_every_second");
            Assert.That(gone, Is.EqualTo(new[] { "two" }));
        }

        [Test]
        public void Tick_MakesNoMemory() {
            var one = new Node { id = "one", kind = "level", scene = "One", next = { new Next { id = "one", condition = "counters.time <= 0" } } };
            one.rules.Add(new Rule { id = "tick", trigger = "_on_every_second", once = false, command = new Command { update_counter = new UpdateCounter { key = "time", delta = 1f, op = CounterOp.Sub } } });
            var scenario = new Scenario { root = one };
            scenario.initial_state.current_node = "one";
            scenario.initial_state.counters["time"] = 5000f;
            var store = new Store(scenario: scenario);
            var clock = new EverySecond();
            void run(int many) {
                for (int i = 0; i < many; i++) { for (int n = clock.Add(delta: 0.5f); n > 0; n--) { store.DispatchTrigger(trigger_id: "_on_every_second"); } }
            }
            run(20);
            long before = GC.GetAllocatedBytesForCurrentThread();
            run(200);
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.LessThan(200), "the function of the test itself makes a little");
        }

        // The words of one game have no place in a frame for all. Two parts of the scene send or hear a word when the scene gives no other, and no flag is set by Germio.
        [Test]
        public void Words_OfAGame_StandInOnePlace() {
            var found = Directory.GetFiles(SCRIPTS, "*.cs", SearchOption.AllDirectories)
                .SelectMany(x => File.ReadLines(x).Where(line => !line.TrimStart().StartsWith("//") && Regex.IsMatch(line, "\"(level_clear|home_touched|is_beat|player_at_home|vol_home)\"")).Select(line => $"{Path.GetFileName(x)}: {line.Trim()}"));
            Assert.That(found, Is.EquivalentTo(new[] { "Home.cs: const string TOUCHED = \"home_touched\";", "NoticeSystem.cs: const string CLEAR_NOTICE = \"level_clear\";" }));
        }

        // What a level ends by is in germio.json. The game says that it has ended, and Germio only knows that: the player stands still, and there is no word of a pause.
        [Test]
        public void EndOfALevel_IsSaidByTheGame() {
            string game = read("Systems/GameSystem.cs");
            Assert.That(game, Does.Contain("public event Action? LevelEnded;").And.Contain("public bool HasEnded { get; private set; }"));
            Assert.That(game, Does.Match(@"public void FireLevelEnded\(\) \{\s+if \(HasEnded\) \{ return; \}\s+HasEnded = true;"));
            Assert.That(read("Players/Human.cs"), Does.Contain("GameSystem.HasEnded"));
            Assert.That(read("Systems/NoticeSystem.cs"), Does.Contain("if (!GameSystem.HasEnded) { MessageText.text = MESSAGE_GAME_PAUSE; }"));
            Assert.That(read("PlayTraceDriver.cs"), Does.Contain("_game.LevelEnded += onEnded;"));
            foreach (string file in Directory.GetFiles(SCRIPTS, "*.cs", SearchOption.AllDirectories)) {
                Assert.That(File.ReadAllText(file), Does.Not.Match(@"HomeReturned|OldWords|HasHome|\bBeat\s*(\{|=[^>])|\.Beat\b|GameSystem\.Home\b"), file);
            }
        }

        // It sends its signal for each touch, and the rules say what comes of it.
        [Test]
        public void Home_OnlySendsItsSignal() {
            string home = read("Triggers/Home.cs");
            Assert.That(Regex.Matches(home, @"Publish\(signal_id: _signal_id\)").Count, Is.EqualTo(1));
            Assert.That(home, Does.Contain("PLAYER_TYPE").And.Contain("VEHICLE_TYPE").And.Not.Contain("Returned"));
        }

        // The first signal of a scene makes no memory either: the lists that it needs are there from the start.
        [Test]
        public void FirstSignalOfAScene_MakesNoMemory() {
            Store make() {
                var deep = new Node { id = "one", kind = "level", scene = "One" };
                Node top = deep;
                for (int i = 0; i < 8; i++) { top = new Node { id = "up_" + i, kind = "world", children = { top } }; }
                var scenario = new Scenario { root = top };
                scenario.initial_state.current_node = "one";
                return new Store(scenario: scenario);
            }
            make().DispatchTrigger(trigger_id: "t");
            Store next = make();
            long before = GC.GetAllocatedBytesForCurrentThread();
            next.DispatchTrigger(trigger_id: "t");
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        // A text for the log is made also when no log is written. So what may come in each frame makes one only when a fault is looked for.
        [TestCase("Systems/NoticeSystem.cs", "NotifyRequested += "), TestCase("Systems/GameSystem.cs", "public void SetFlag(")]
        public void Log_OfWhatMayComeInEachFrame_IsForLookingOnly(string file, string from) {
            string text = read(file);
            text = text.Substring(text.IndexOf(from, StringComparison.Ordinal));
            text = text.Substring(0, text.IndexOf(from.StartsWith("public") ? "\n        }" : "\n            };", StringComparison.Ordinal));
            foreach (Match one in Regex.Matches(text, @"[^\n]*GermioLog\.Write")) {
                Assert.That(one.Value, Does.Contain("if (GermioLog.Detailed)"));
            }
            Assert.That(text, Does.Contain("GermioLog.Write"));
        }

        // Unity is needed for the rest, so its text is read.
        [Test]
        public void GameSystem_SendsTheSecond_OnlyWhenItIsReadyAndHere() {
            string text = read("Systems/GameSystem.cs");
            Assert.That(text, Does.Match(@"if \(!IsReady \|\| IsLeaving\) \{ return; \}\s*_store\.StepSignals\(seconds: Time\.deltaTime\);\s*for \(int left = _second\.Add\(delta: Time\.deltaTime\); left > 0 && !IsLeaving; left--\)"));
            Assert.That(text, Does.Contain("Publish(signal_id: \"_on_every_second\")"));
        }

        // Both ways into a scene go by the one door that a game may put its own reader in.
        [Test]
        public void GameSystem_ReadsAScene_InOnePlace() {
            string text = read("Systems/GameSystem.cs");
            Assert.That(Regex.Matches(text, @"\bLoadScene\(sceneName").Count, Is.EqualTo(1));
            Assert.That(Regex.Matches(text, @"\breadScene\(").Count, Is.EqualTo(3));
            Assert.That(text, Does.Contain("Application.quitting += leave;").And.Contain("Application.quitting -= leave;"));
            Assert.That(text, Does.Contain("public Action<string>? SceneReader { get; set; }"));
        }

        [TestCase("Triggers/TouchSignal.cs", "OnTriggerEnterAsObservable"), TestCase("Triggers/TouchSignal.cs", "OnCollisionEnterAsObservable"), TestCase("Triggers/TouchSignal.cs", "_who"), TestCase("Triggers/GoneSignal.cs", "void OnDisable()"), TestCase("Triggers/GoneSignal.cs", "gameObject.scene.isLoaded"), TestCase("Triggers/GoneSignal.cs", "IsLeaving")]
        public void Triggers_HaveTheirParts(string file, string part) {
            Assert.That(read(file), Does.Contain(part).And.Contain("Publish(signal_id: _signal_id)"));
        }

        static string read(string file) {
            string path = Path.Combine(SCRIPTS, file);
            return File.Exists(path) ? File.ReadAllText(path) : "";
        }
    }
}
