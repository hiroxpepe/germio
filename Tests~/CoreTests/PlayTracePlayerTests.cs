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
        }

        [Test, Description("Lines with a stopped time go on by one line a step")]
        public void Step_GoesOnByOneLineWhileTheTimeIsStopped() {
            var player = new PlayTracePlayer(text: traceOf(("0", ""), ("1", "y"), ("1", ""), ("1", "a")));
            Assert.That(player.Step(time: 0), Is.EqualTo(0));
            Assert.That(player.Step(time: 1.5), Is.EqualTo(bitOf("y")));
            Assert.That(player.Step(time: 1.5), Is.EqualTo(0));
            Assert.That(player.Done, Is.False);
            Assert.That(player.Step(time: 1.5), Is.EqualTo(bitOf("a")));
            Assert.That(player.Done, Is.True);
        }

        [Test, Description("After the end, the last line is given again")]
        public void Step_AfterTheEnd_GivesTheLastLine() {
            var player = new PlayTracePlayer(text: traceOf(("0", ""), ("1", "a")));
            player.Step(time: 2);
            Assert.That(player.Step(time: 9), Is.EqualTo(bitOf("a")));
            Assert.That(player.Done, Is.True);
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
