// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System;
using NUnit.Framework;
using Germio.Core;

namespace Germio.Tests.Core {
    /// <summary>
    /// Things that are done after a fixed time (germio TASK-113): the stop of a jump.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class DelayLineTests {
#nullable enable

        [Test, Description("With nothing put in there is nothing to do")]
        public void TryEnd_Empty_IsFalse() {
            Assert.That(new DelayLine(seconds: 0.05f, size: 4).TryEnd(now: 100f), Is.False);
        }

        [Test, Description("A thing comes when its time is there, and one time only")]
        public void TryEnd_ComesOneTimeWhenItsTimeIsThere() {
            DelayLine line = new(seconds: 0.05f, size: 4);
            line.Begin(now: 1f);
            Assert.That(line.TryEnd(now: 1.04f), Is.False);
            Assert.That(line.TryEnd(now: 1.06f), Is.True);
            Assert.That(line.TryEnd(now: 1.06f), Is.False);
        }

        [Test, Description("Three steps of the physics put in three things, and each comes at its own time")]
        public void TryEnd_KeepsEachThingApart() {
            DelayLine line = new(seconds: 0.05f, size: 4);
            line.Begin(now: 1f);
            line.Begin(now: 1.02f);
            line.Begin(now: 1.04f);
            Assert.That(ends(line: line, now: 1.06f), Is.EqualTo(1));
            Assert.That(ends(line: line, now: 1.20f), Is.EqualTo(2));
            Assert.That(ends(line: line, now: 9f), Is.EqualTo(0));
        }

        [Test, Description("The time that does not go on, as in a pause, lets nothing come")]
        public void TryEnd_InAPause_IsFalse() {
            DelayLine line = new(seconds: 0.05f, size: 4);
            line.Begin(now: 1f);
            Assert.That(ends(line: line, now: 1f), Is.EqualTo(0));
        }

        [Test, Description("More things than there are places are left out, and those before are kept")]
        public void Begin_WhenFull_LeavesTheNewOneOut() {
            DelayLine line = new(seconds: 0.05f, size: 2);
            line.Begin(now: 1f);
            line.Begin(now: 1f);
            line.Begin(now: 1f);
            Assert.That(ends(line: line, now: 2f), Is.EqualTo(2));
            line.Begin(now: 3f);
            Assert.That(ends(line: line, now: 4f), Is.EqualTo(1));
        }

        [Test, Description("It makes nothing in memory")]
        public void Line_MakesNothing() {
            DelayLine line = new(seconds: 0.05f, size: 4);
            int count = play(line: line);
            long before = GC.GetAllocatedBytesForCurrentThread();
            count += play(line: line);
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
            Assert.That(count, Is.EqualTo(200));
        }

        static int play(DelayLine line) {
            int count = 0;
            for (int i = 0; i < 100; i++) {
                line.Begin(now: i);
                count += ends(line: line, now: i + 0.5f);
            }
            return count;
        }

        static int ends(DelayLine line, float now) {
            int count = 0;
            while (line.TryEnd(now: now)) { count++; }
            return count;
        }
    }
}
