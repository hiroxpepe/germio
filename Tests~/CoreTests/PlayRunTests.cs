// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System;
using System.Linq;
using NUnit.Framework;

using Germio.Core;

namespace Germio.Tests.Core {
    /// <summary>
    /// Unit tests for <see cref="PlayRunLogic"/>, <see cref="PlayDecisions"/>,
    /// <see cref="PlayShotFrames"/> and <see cref="GroundProbe"/> (germio TASK-102).
    /// No Unity is needed at all.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class PlayRunTests {
#nullable enable

        const double FRAME = 1.0 / 120;

        static int bitOf(string name) => 1 << ButtonSet.IndexOf(name: name);

        static string record(string runs, string scene = "Level_1", double frame_seconds = FRAME) =>
            "{ \"schema_version\": 1, \"scene\": \"" + scene + "\", \"frame_seconds\": "
            + frame_seconds.ToString("R", System.Globalization.CultureInfo.InvariantCulture)
            + ", \"runs\": " + runs + " }";

        static PlayRecord read(string runs) => PlayRecordReader.Read(json: record(runs: runs)).Record!;

        // ---- PlayRunLogic ----------------------------------------------------

        [Test, Description("StartPlay of a good file, the same scene and frame: null, and Mode is Play")]
        public void StartPlay_GoodFile_StartsPlay() {
            var logic = new PlayRunLogic();

            Assert.That(logic.StartPlay(json: record(runs: "[ { \"frames\": 1, \"held\": [] } ]"), scene: "Level_1", frame_seconds: FRAME), Is.Null);
            Assert.That(logic.Mode, Is.EqualTo(PlayMode.Play));
        }

        [Test, Description("StartPlay of text that is not JSON: P001, and Mode stays None")]
        public void StartPlay_NotJson_GivesP001() {
            var logic = new PlayRunLogic();

            Assert.That(logic.StartPlay(json: "not json", scene: "Level_1", frame_seconds: FRAME), Does.StartWith("P001"));
            Assert.That(logic.Mode, Is.EqualTo(PlayMode.None));
        }

        [Test, Description("StartPlay with another scene: refused scene")]
        public void StartPlay_OtherScene_IsRefused() {
            var logic = new PlayRunLogic();

            Assert.That(logic.StartPlay(json: record(runs: "[ { \"frames\": 1, \"held\": [] } ]"), scene: "Level_2", frame_seconds: FRAME),
                Does.StartWith("refused scene"));
            Assert.That(logic.Mode, Is.EqualTo(PlayMode.None));
        }

        [Test, Description("StartPlay with another frame time: refused frame_seconds")]
        public void StartPlay_OtherFrameTime_IsRefused() {
            var logic = new PlayRunLogic();

            Assert.That(logic.StartPlay(json: record(runs: "[ { \"frames\": 1, \"held\": [] } ]"), scene: "Level_1", frame_seconds: 0.02),
                Does.StartWith("refused frame_seconds"));
        }

        [Test, Description("Play: frames before ready give 0 and are not counted; then the file; then file_end")]
        public void Step_Play_GivesTheFileAfterReady() {
            var logic = new PlayRunLogic();
            logic.StartPlay(json: record(runs: "[ { \"frames\": 2, \"held\": [] }, { \"frames\": 1, \"held\": [\"up\"] } ]"), scene: "Level_1", frame_seconds: FRAME);

            for (int i = 0; i < 2; i++) {
                Assert.That(logic.Step(ready: false, device_held: bitOf(name: "b"), held: out int waiting), Is.True);
                Assert.That(waiting, Is.EqualTo(0));
            }
            Assert.That(logic.Frame, Is.EqualTo(0));
            int[] want = { 0, 0, bitOf(name: "up") };
            foreach (int one in want) {
                Assert.That(logic.Step(ready: true, device_held: bitOf(name: "b"), held: out int held), Is.True);
                Assert.That(held, Is.EqualTo(one));
            }
            Assert.That(logic.Step(ready: true, device_held: 0, held: out int after), Is.False);
            Assert.That(after, Is.EqualTo(0));
            Assert.That(logic.EndReason, Is.EqualTo("file_end"));
            Assert.That(logic.Mode, Is.EqualTo(PlayMode.None));
            Assert.That(logic.Frame, Is.EqualTo(3));
        }

        [Test, Description("Record: ready frames are taken; Stop gives a text that reads back as the same runs")]
        public void Stop_Record_GivesTheRunsTaken() {
            var logic = new PlayRunLogic();
            logic.StartRecord();
            logic.Step(ready: false, device_held: bitOf(name: "b"), held: out _);
            logic.Step(ready: true, device_held: 0, held: out _);
            logic.Step(ready: true, device_held: 0, held: out _);
            logic.Step(ready: true, device_held: bitOf(name: "up"), held: out int last);

            string? text = logic.Stop(scene: "Level_1", frame_seconds: FRAME, reason: "stopped");
            var check = PlayRecordReader.Read(json: text!);

            Assert.That(last, Is.EqualTo(bitOf(name: "up")));
            Assert.That(check.Errors, Is.Empty);
            Assert.That(check.Record!.runs.Count, Is.EqualTo(2));
            Assert.That(check.Record.runs[0].frames, Is.EqualTo(2));
            Assert.That(check.Record.runs[0].held, Is.Empty);
            Assert.That(check.Record.runs[1].frames, Is.EqualTo(1));
            Assert.That(check.Record.runs[1].held, Is.EqualTo(new[] { "up" }));
            Assert.That(logic.EndReason, Is.EqualTo("stopped"));
        }

        [Test, Description("Record with no ready frame: Stop gives null")]
        public void Stop_RecordWithNoFrame_GivesNull() {
            var logic = new PlayRunLogic();
            logic.StartRecord();
            logic.Step(ready: false, device_held: 0, held: out _);

            Assert.That(logic.Stop(scene: "Level_1", frame_seconds: FRAME, reason: "stopped"), Is.Null);
        }

        [Test, Description("Mode None: Step gives 0 and false")]
        public void Step_None_GivesNothing() {
            var logic = new PlayRunLogic();

            Assert.That(logic.Step(ready: true, device_held: bitOf(name: "up"), held: out int held), Is.False);
            Assert.That(held, Is.EqualTo(0));
        }

        [Test, Description("64 ready steps of play make nothing new")]
        public void Step_SixtyFourFramesOfPlay_MakesNothingNew() {
            var logic = new PlayRunLogic();
            logic.StartPlay(json: record(runs: "[ { \"frames\": 100, \"held\": [\"up\"] } ]"), scene: "Level_1", frame_seconds: FRAME);
            // warm up (JIT)
            logic.Step(ready: true, device_held: 0, held: out int sum);

            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 64; i++) {
                logic.Step(ready: true, device_held: 0, held: out int held);
                sum ^= held;
            }
            long after = GC.GetAllocatedBytesForCurrentThread();

            Assert.That(after - before, Is.EqualTo(0), "Step is the hot path; it must make nothing new at all.");
            Assert.That(sum >= 0 || sum < 0, Is.True);
        }

        // ---- PlayDecisions ----------------------------------------------

        [Test, Description("Three runs: y and up go down at 2, y comes up at 5")]
        public void Find_ThreeRuns_GivesEachChange() {
            var found = PlayDecisions.Find(record: read(runs:
                "[ { \"frames\": 2, \"held\": [] }, { \"frames\": 3, \"held\": [\"up\", \"y\"] }, { \"frames\": 1, \"held\": [\"up\"] } ]"));

            Assert.That(found.Select(d => d.Frame + " " + d.Button + " " + (d.Pressed ? "down" : "up")),
                Is.EqualTo(new[] { "2 y down", "2 up down", "5 y up" }));
        }

        [Test, Description("A first run holding b: b goes down at 0, first")]
        public void Find_FirstRunHoldingB_StartsWithB() {
            var found = PlayDecisions.Find(record: read(runs:
                "[ { \"frames\": 2, \"held\": [\"b\"] }, { \"frames\": 1, \"held\": [] } ]"));

            Assert.That(found[0].Frame, Is.EqualTo(0));
            Assert.That(found[0].Button, Is.EqualTo("b"));
            Assert.That(found[0].Pressed, Is.True);
        }

        [Test, Description("One run: only its buttons, at frame 0")]
        public void Find_OneRun_GivesItsButtonsAtZero() {
            var found = PlayDecisions.Find(record: read(runs: "[ { \"frames\": 5, \"held\": [\"right\"] } ]"));

            Assert.That(found.Count, Is.EqualTo(1));
            Assert.That(found[0].Frame, Is.EqualTo(0));
            Assert.That(found[0].Button, Is.EqualTo("right"));
        }

        // ---- PlayShotFrames --------------------------------------------------

        [Test, Description("Choices at 100 and 200: 40, 70, 100, 140, 170, 200")]
        public void Of_TwoChoices_GivesSixFrames() {
            var decisions = new[] { new PlayDecision(frame: 100, button: "b", pressed: true), new PlayDecision(frame: 200, button: "b", pressed: false) };

            Assert.That(PlayShotFrames.Of(decisions: decisions, before: PlayShotFrames.BEFORE), Is.EqualTo(new[] { 40, 70, 100, 140, 170, 200 }));
        }

        [Test, Description("A choice at 10: 0 and 10")]
        public void Of_EarlyChoice_GivesNoFrameUnderZero() {
            var decisions = new[] { new PlayDecision(frame: 10, button: "up", pressed: true) };

            Assert.That(PlayShotFrames.Of(decisions: decisions, before: PlayShotFrames.BEFORE), Is.EqualTo(new[] { 0, 10 }));
        }

        // ---- GroundProbe -----------------------------------------------------

        static float? flatWithGap(float x, float z) => x < 2f ? 0f : (x < 3f ? (float?) null : 0f);

        static float? flatWithLowerGround(float x, float z) => x < 2f ? 0f : (x < 3f ? (float?) null : -0.25f);

        static float? flat(float x, float z) => 0f;

        static float? stepUp(float x, float z) => x < 1.5f ? 0f : 1f;

        [Test, Description("A gap from 2 to 3: edge 2, gap 1, next height 0")]
        public void Look_Gap_GivesEdgeAndGap() {
            var look = GroundProbe.Look(x: 0f, z: 0f, dir_x: 1f, dir_z: 0f, foot_y: 0f, ground_y: flatWithGap);

            Assert.That(look.EdgeDistance, Is.EqualTo(2f).Within(0.051f));
            Assert.That(look.GapLength, Is.EqualTo(1f).Within(0.051f));
            Assert.That(look.NextHeight, Is.EqualTo(0f).Within(0.001f));
        }

        [Test, Description("The ground after the gap 0.25 lower: next height -0.25")]
        public void Look_LowerGround_GivesNextHeight() {
            var look = GroundProbe.Look(x: 0f, z: 0f, dir_x: 1f, dir_z: 0f, foot_y: 0f, ground_y: flatWithLowerGround);

            Assert.That(look.NextHeight, Is.EqualTo(-0.25f).Within(0.001f));
        }

        [Test, Description("Flat ground all the way: no edge, no gap")]
        public void Look_Flat_GivesNoEdge() {
            var look = GroundProbe.Look(x: 0f, z: 0f, dir_x: 0f, dir_z: 1f, foot_y: 0f, ground_y: flat);

            Assert.That(look.EdgeDistance, Is.EqualTo(-1f));
            Assert.That(look.GapLength, Is.EqualTo(-1f));
        }

        [Test, Description("A step up of 1 at 1.5: rise at 1.5 of 1, no edge")]
        public void Look_StepUp_GivesRise() {
            var look = GroundProbe.Look(x: 0f, z: 0f, dir_x: 1f, dir_z: 0f, foot_y: 0f, ground_y: stepUp);

            Assert.That(look.RiseDistance, Is.EqualTo(1.5f).Within(0.051f));
            Assert.That(look.RiseHeight, Is.EqualTo(1f).Within(0.001f));
            Assert.That(look.EdgeDistance, Is.EqualTo(-1f));
        }

        [Test, Description("A way of 0: all distances -1")]
        public void Look_NoWay_GivesNothing() {
            var look = GroundProbe.Look(x: 0f, z: 0f, dir_x: 0f, dir_z: 0f, foot_y: 0f, ground_y: flatWithGap);

            Assert.That(look.EdgeDistance, Is.EqualTo(-1f));
            Assert.That(look.GapLength, Is.EqualTo(-1f));
            Assert.That(look.RiseDistance, Is.EqualTo(-1f));
        }

        [Test, Description("64 calls of Look with a function made once make nothing new")]
        public void Look_SixtyFourCalls_MakeNothingNew() {
            Func<float, float, float?> ground = flatWithGap;
            // warm up (JIT)
            float sum = GroundProbe.Look(x: 0f, z: 0f, dir_x: 1f, dir_z: 0f, foot_y: 0f, ground_y: ground).EdgeDistance;

            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 64; i++) {
                sum += GroundProbe.Look(x: 0f, z: 0f, dir_x: 1f, dir_z: 0f, foot_y: 0f, ground_y: ground).GapLength;
            }
            long after = GC.GetAllocatedBytesForCurrentThread();

            Assert.That(after - before, Is.EqualTo(0), "Look is called at each picture; it must make nothing new.");
            Assert.That(sum, Is.Not.NaN);
        }

        // ---- GroundProbe.DropHeight (germio TASK-106) -------------------------

        [Test]
        public void GroundProbeLook_LowerGroundAfterTheEdge_GivesTheDrop() {
            Func<float, float, float?> lower = (x, z) => x <= 2f ? 0f : -2.25f;
            GroundLook look = GroundProbe.Look(x: 0f, z: 0f, dir_x: 1f, dir_z: 0f, foot_y: 0f, ground_y: lower);
            Assert.That(look.EdgeDistance, Is.EqualTo(2f).Within(0.051f));
            Assert.That(look.DropHeight, Is.EqualTo(2.25f).Within(0.001f));
            Assert.That(look.GapLength, Is.EqualTo(-1f));
        }

        [Test]
        public void GroundProbeLook_NoGroundAfterTheEdge_GivesNoDrop() {
            Func<float, float, float?> none = (x, z) => x <= 2f ? 0f : (float?) null;
            Assert.That(GroundProbe.Look(x: 0f, z: 0f, dir_x: 1f, dir_z: 0f, foot_y: 0f, ground_y: none).DropHeight, Is.EqualTo(-1f));
        }

        [Test]
        public void GroundProbeLook_FlatGround_GivesNoDrop() {
            Func<float, float, float?> flat = (x, z) => 0f;
            Assert.That(GroundProbe.Look(x: 0f, z: 0f, dir_x: 1f, dir_z: 0f, foot_y: 0f, ground_y: flat).DropHeight, Is.EqualTo(-1f));
        }

        [Test]
        public void GroundLook_MadeWithFiveValues_GivesNoDrop() {
            var look = new GroundLook(edge_distance: 1f, gap_length: 1f, next_height: 0f, rise_distance: -1f, rise_height: 0f);
            Assert.That(look.DropHeight, Is.EqualTo(-1f));
        }

        // ---- GroundProbe.NextLength (germio TASK-108) -------------------------

        static float nextLengthOf(Func<float, float, float?> ground) {
            return GroundProbe.Look(x: 0f, z: 0f, dir_x: 1f, dir_z: 0f, foot_y: 0f, ground_y: ground).NextLength;
        }

        [Test]
        public void GroundProbeLook_GroundPastAGap_GivesItsLength() {
            Assert.That(nextLengthOf(ground: (x, z) => x <= 2f ? 0f : x < 3f ? (float?) null : x <= 4.5f ? 0f : (float?) null), Is.EqualTo(1.5f).Within(0.051f));
        }

        [Test]
        public void GroundProbeLook_GroundUnderAnEdge_GivesItsLength() {
            Assert.That(nextLengthOf(ground: (x, z) => x <= 2f ? 0f : x <= 4.5f ? -2.25f : (float?) null), Is.EqualTo(2.5f).Within(0.051f));
        }

        [Test]
        public void GroundProbeLook_GroundPastAGapToTheEnd_GivesWhatIsLeft() {
            Assert.That(nextLengthOf(ground: (x, z) => x <= 2f ? 0f : x < 3f ? (float?) null : 0f), Is.EqualTo(3f).Within(0.051f));
        }

        [Test]
        public void GroundProbeLook_ARiseFirst_GivesTheLengthOfTheRisenGround() {
            Assert.That(nextLengthOf(ground: (x, z) => x < 1.5f ? 0f : x <= 2.5f ? 1f : 0f), Is.EqualTo(1f).Within(0.051f));
        }

        [Test]
        public void GroundProbeLook_FlatGround_GivesNoLength() {
            Assert.That(nextLengthOf(ground: (x, z) => 0f), Is.EqualTo(-1f));
        }

        // ---- GroundProbe.HeadRoom (germio TASK-109) ---------------------------

        [Test]
        public void GroundProbeLook_SomethingOverTheHead_GivesTheRoom() {
            GroundLook look = GroundProbe.Look(x: 0f, z: 0f, dir_x: 1f, dir_z: 0f, foot_y: 0f, ground_y: (x, z) => 0f, over_y: (x, z) => x >= 1f && x <= 3f ? 2.25f : (float?) null);
            Assert.That(look.HeadRoom, Is.EqualTo(2.25f).Within(0.001f));
        }

        [Test]
        public void GroundProbeLook_NoOverY_GivesNoRoom() {
            Assert.That(GroundProbe.Look(x: 0f, z: 0f, dir_x: 1f, dir_z: 0f, foot_y: 0f, ground_y: (x, z) => 0f).HeadRoom, Is.EqualTo(-1f));
        }

        [Test]
        public void GroundProbeLook_SomethingOverPastTheGroundLandedOn_GivesNoRoom() {
            GroundLook look = GroundProbe.Look(x: 0f, z: 0f, dir_x: 1f, dir_z: 0f, foot_y: 0f, ground_y: (x, z) => x <= 2f ? 0f : x < 3f ? (float?) null : x <= 4f ? 0f : (float?) null, over_y: (x, z) => x >= 5f && x <= 6f ? 1f : (float?) null);
            Assert.That(look.HeadRoom, Is.EqualTo(-1f));
        }
    }
}
