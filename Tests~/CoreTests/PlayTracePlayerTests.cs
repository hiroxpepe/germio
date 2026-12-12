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

        [Test, Description("Each step gives the held buttons of the last line whose time is come")]
        public void Step_GivesTheLineOfTheTime() {
            var player = new PlayTracePlayer(text: traceOf(("0", ""), ("0.5", "up"), ("1", "b+up")));
            Assert.That(player.Step(time: 0), Is.EqualTo(0));
            Assert.That(player.Step(time: 0.6), Is.EqualTo(bitOf("up")));
            Assert.That(player.Done, Is.False);
            Assert.That(player.Step(time: 1.2), Is.EqualTo(bitOf("b") | bitOf("up")));
            Assert.That(player.Done, Is.True);
            Assert.That(player.Step(time: 2), Is.EqualTo(0));
        }

        [Test, Description("A stopped time (the clear) ends the trace, and no button is given after it")]
        public void Step_EndsWhereTheTimeIsStopped() {
            var player = new PlayTracePlayer(text: traceOf(("0", ""), ("1", "y"), ("1", ""), ("1", "a")));
            Assert.That(player.Step(time: 0), Is.EqualTo(0));
            Assert.That(player.Step(time: 1.5), Is.EqualTo(bitOf("y")));
            Assert.That(player.Done, Is.True);
            Assert.That(player.Step(time: 1.5), Is.EqualTo(0));
        }

        [Test, Description("Lines at time 0 with the same time, as at the start of a level, are gone over")]
        public void Step_GoesOverTheSameTimeAtTheStart() {
            var player = new PlayTracePlayer(text: traceOf(("0", ""), ("0", ""), ("1", "up")));
            Assert.That(player.Step(time: 0), Is.EqualTo(0));
            Assert.That(player.Done, Is.False);
            Assert.That(player.Step(time: 1), Is.EqualTo(bitOf("up")));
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

        static string traceOf(params (string time, string held)[] lines) {
            var text = new System.Text.StringBuilder();
            text.Append(PlayTraceLine.HEAD).Append('\n');
            for (int i = 0; i < lines.Length; i++) {
                text.Append(i).Append('\t').Append(lines[i].time).Append('\t').Append(lines[i].held)
                    .Append("\t0.000\t0.000\t0.000\t0.000\t0.000\t0.000\t0.000\t1\t0\t0\t0\tGround_1\t0.000\n");
            }
            return text.ToString();
        }
    }
}
