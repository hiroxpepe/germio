// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Germio.Core;

namespace Germio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The play back of a trace of the master, by the time of the level (TASK-111).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class PlayTracePlayerTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The steps by time

        [Test, Description("The line is taken by the place of the body, ahead of or behind the time")]
        public void Step_TakesTheLineByThePlace() {
            var player = new PlayTracePlayer(text: traceOf((0, 0, ""), (0.5, 1, "up"), (1, 2, "b+up")));
            Assert.That(player.Step(time: 0, x: 0f, y: 0f, z: 0f), Is.EqualTo(0));
            Assert.That(player.Step(time: 0.1, x: 0f, y: 0f, z: 1f), Is.EqualTo(bitOf("up")));
            Assert.That(player.Step(time: 2, x: 0f, y: 0f, z: 1f), Is.EqualTo(bitOf("up")));
            Assert.That(player.Done, Is.False);
        }

        [Test, Description("Lines at the same place (a turn where the body stands) are taken by the time")]
        public void Step_TakesTheLineByTheTimeAtTheSamePlace() {
            var player = new PlayTracePlayer(text: traceOf((0, 0, ""), (0.5, 0, "left"), (1, 0, ""), (1.5, 1, "up")));
            Assert.That(player.Step(time: 0.6, x: 0f, y: 0f, z: 0f), Is.EqualTo(bitOf("left")));
            Assert.That(player.Step(time: 1.1, x: 0f, y: 0f, z: 0f), Is.EqualTo(0));
            Assert.That(player.Step(time: 1.6, x: 0f, y: 0f, z: 1f), Is.EqualTo(bitOf("up")));
            Assert.That(player.Done, Is.True);
        }

        [Test, Description("The lines from where the time is stopped (the clear) are not taken")]
        public void New_TakesNoLinesAfterTheTimeIsStopped() {
            var player = new PlayTracePlayer(text: traceOf((0, 0, ""), (1, 1, "y+up"), (1, 1, ""), (1, 1, "a")));
            Assert.That(player.Count, Is.EqualTo(2));
            Assert.That(player.Step(time: 1, x: 0f, y: 0f, z: 1f), Is.EqualTo(bitOf("y") | bitOf("up")));
            Assert.That(player.Done, Is.True);
        }

        [Test, Description("After the end, the last line with a way button is given")]
        public void Step_AfterTheEnd_GivesTheLastWay() {
            var player = new PlayTracePlayer(text: traceOf((0, 0, ""), (1, 1, "y+up"), (2, 2, "y")));
            Assert.That(player.Step(time: 1, x: 0f, y: 0f, z: 1f), Is.EqualTo(bitOf("y") | bitOf("up")));
            Assert.That(player.Step(time: 2, x: 0f, y: 0f, z: 2f), Is.EqualTo(bitOf("y")));
            Assert.That(player.Done, Is.True);
            Assert.That(player.Step(time: 3, x: 0f, y: 0f, z: 2f), Is.EqualTo(bitOf("y") | bitOf("up")));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // One press at a time

        [Test, Description("A beat is true on the first step, then once each time the given seconds are gone")]
        public void Beat_IsTrueOnceEachTime() {
            var beat = new ButtonBeat(every: 0.5);
            Assert.That(beat.Step(time: 0), Is.True);
            Assert.That(beat.Step(time: 0.1), Is.False);
            Assert.That(beat.Step(time: 0.49), Is.False);
            Assert.That(beat.Step(time: 0.5), Is.True);
            Assert.That(beat.Step(time: 0.6), Is.False);
            Assert.That(beat.Step(time: 1.0), Is.True);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        static int bitOf(string name) {
            return 1 << ButtonSet.IndexOf(name: name);
        }

        static string traceOf(params (double time, double z, string held)[] lines) {
            var text = new System.Text.StringBuilder();
            text.Append(PlayTraceLine.HEAD).Append('\n');
            for (int i = 0; i < lines.Length; i++) {
                text.Append(i).Append('\t').Append(lines[i].time.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append('\t').Append(lines[i].held)
                    .Append("\t0.000\t0.000\t").Append(lines[i].z.ToString(System.Globalization.CultureInfo.InvariantCulture))
                    .Append("\t0.000\t0.000\t0.000\t0.000\t1\t0\t0\t0\tGround_1\t0.000\n");
            }
            return text.ToString();
        }
    }
}
