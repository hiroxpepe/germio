// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System;
using NUnit.Framework;

using Germio.Core;

namespace Germio.Tests.Core {
    /// <summary>
    /// Unit tests for <see cref="PlayRecordReader"/>, <see cref="PlayRecordPlayer"/>
    /// and <see cref="PlayRecordWriter"/> (germio TASK-101). No Unity is needed at all.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class PlayRecordTests {
#nullable enable

        const string GOOD = @"{
            ""schema_version"": 1,
            ""scene"": ""Level_1"",
            ""frame_seconds"": 0.02,
            ""runs"": [
                { ""frames"": 50,  ""held"": [] },
                { ""frames"": 120, ""held"": [""up"", ""y""] }
            ]
        }";

        static int bitOf(string name) => 1 << ButtonSet.IndexOf(name: name);

        static string withRuns(string runs) =>
            @"{ ""schema_version"": 1, ""scene"": ""Level_1"", ""frame_seconds"": 0.02, ""runs"": " + runs + " }";

        static string firstError(string json) {
            var check = PlayRecordReader.Read(json: json);
            Assert.That(check.Errors.Count, Is.GreaterThan(0), "no error was found");
            Assert.That(check.Record, Is.Null, "a record was given with an error");
            return check.Errors[0];
        }

        [Test, Description("The good file: no error, and the scene, the time of a frame and the runs are read")]
        public void Read_GoodFile_GivesTheRecord() {
            var check = PlayRecordReader.Read(json: GOOD);

            Assert.That(check.Errors, Is.Empty);
            Assert.That(check.Record, Is.Not.Null);
            Assert.That(check.Record!.scene, Is.EqualTo("Level_1"));
            Assert.That(check.Record.frame_seconds, Is.EqualTo(0.02).Within(1e-12));
            Assert.That(check.Record.runs.Count, Is.EqualTo(2));
            Assert.That(check.Record.runs[1].frames, Is.EqualTo(120));
            Assert.That(check.Record.runs[1].held, Is.EqualTo(new[] { "up", "y" }));
        }

        [Test, Description("Text that is not JSON gives P001")]
        public void Read_NotJson_GivesP001() {
            Assert.That(firstError(json: "not json"), Does.StartWith(PlayRecordReader.NOT_JSON));
        }

        [Test, Description("schema_version 2 gives P002")]
        public void Read_SchemaVersionTwo_GivesP002() {
            Assert.That(firstError(json: GOOD.Replace(@"""schema_version"": 1", @"""schema_version"": 2")),
                Does.StartWith(PlayRecordReader.WRONG_SHAPE));
        }

        [Test, Description("An empty scene gives P003")]
        public void Read_EmptyScene_GivesP003() {
            Assert.That(firstError(json: GOOD.Replace(@"""Level_1""", @"""""")),
                Does.StartWith(PlayRecordReader.NO_SCENE));
        }

        [Test, Description("frame_seconds 0 gives P004")]
        public void Read_FrameSecondsZero_GivesP004() {
            Assert.That(firstError(json: GOOD.Replace("0.02", "0")), Does.StartWith(PlayRecordReader.NO_FRAME_TIME));
        }

        [Test, Description("No run gives P005")]
        public void Read_NoRun_GivesP005() {
            Assert.That(firstError(json: withRuns(runs: "[]")), Does.StartWith(PlayRecordReader.NO_RUN));
        }

        [Test, Description("The second run with 0 frames gives P006, and names runs[1]")]
        public void Read_SecondRunWithNoFrame_GivesP006() {
            string error = firstError(json: withRuns(runs: @"[ { ""frames"": 1, ""held"": [] }, { ""frames"": 0, ""held"": [] } ]"));

            Assert.That(error, Does.StartWith(PlayRecordReader.RUN_TOO_SHORT));
            Assert.That(error, Does.Contain("runs[1]"));
        }

        [Test, Description("A run holding jump gives P007, and names jump")]
        public void Read_UnknownName_GivesP007() {
            string error = firstError(json: withRuns(runs: @"[ { ""frames"": 1, ""held"": [""jump""] } ]"));

            Assert.That(error, Does.StartWith(PlayRecordReader.NO_SUCH_BUTTON));
            Assert.That(error, Does.Contain("jump"));
        }

        [Test, Description("A run holding up two times gives P008")]
        public void Read_NameTwoTimes_GivesP008() {
            Assert.That(firstError(json: withRuns(runs: @"[ { ""frames"": 1, ""held"": [""up"", ""up""] } ]")),
                Does.StartWith(PlayRecordReader.BUTTON_TWO_TIMES));
        }

        [Test, Description("Two runs give their held values frame by frame, then false with 0")]
        public void Next_TwoRuns_GivesEachFrameThenStops() {
            var check = PlayRecordReader.Read(json: withRuns(runs: @"[ { ""frames"": 2, ""held"": [] }, { ""frames"": 3, ""held"": [""up"", ""y""] } ]"));
            var player = new PlayRecordPlayer(record: check.Record!);
            int up_and_y = bitOf(name: "up") | bitOf(name: "y");
            int[] want = { 0, 0, up_and_y, up_and_y, up_and_y };

            Assert.That(player.FrameCount, Is.EqualTo(5));
            foreach (int one in want) {
                Assert.That(player.Next(held: out int held), Is.True);
                Assert.That(held, Is.EqualTo(one));
            }
            Assert.That(player.Next(held: out int after), Is.False);
            Assert.That(after, Is.EqualTo(0));
            Assert.That(player.Frame, Is.EqualTo(5));
        }

        [Test, Description("64 frames of Next make nothing new")]
        public void Next_SixtyFourFrames_MakesNothingNew() {
            var check = PlayRecordReader.Read(json: withRuns(runs: @"[ { ""frames"": 100, ""held"": [""up""] } ]"));
            var player = new PlayRecordPlayer(record: check.Record!);
            // warm up (JIT)
            player.Next(held: out int sum);

            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 64; i++) {
                player.Next(held: out int held);
                sum ^= held;
            }
            long after = GC.GetAllocatedBytesForCurrentThread();

            Assert.That(after - before, Is.EqualTo(0),
                "Next is the hot path; it must make nothing new at all.");
            Assert.That(sum >= 0 || sum < 0, Is.True);
        }

        [Test, Description("The writer: three frames of nothing, two of up, read back as two runs")]
        public void ToJSON_ReadBack_GivesTheSameRuns() {
            var writer = new PlayRecordWriter();
            writer.Add(held: 0);
            writer.Add(held: 0);
            writer.Add(held: 0);
            writer.Add(held: bitOf(name: "up"));
            writer.Add(held: bitOf(name: "up"));

            var check = PlayRecordReader.Read(json: writer.ToJSON(scene: "Level_1", frame_seconds: 0.02));

            Assert.That(check.Errors, Is.Empty);
            Assert.That(check.Record!.runs.Count, Is.EqualTo(2));
            Assert.That(check.Record.runs[0].frames, Is.EqualTo(3));
            Assert.That(check.Record.runs[0].held, Is.Empty);
            Assert.That(check.Record.runs[1].frames, Is.EqualTo(2));
            Assert.That(check.Record.runs[1].held, Is.EqualTo(new[] { "up" }));
        }

        [Test, Description("A writer with no frame gives a text that reads back as P005")]
        public void ToJSON_NoFrame_ReadsBackAsP005() {
            var writer = new PlayRecordWriter();

            Assert.That(firstError(json: writer.ToJSON(scene: "Level_1", frame_seconds: 0.02)),
                Does.StartWith(PlayRecordReader.NO_RUN));
        }
    }
}
