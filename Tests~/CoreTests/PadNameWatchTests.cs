// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System;
using NUnit.Framework;
using Germio.Core;

namespace Germio.Tests.Core {
    /// <summary>
    /// The decision table of when the name of a pad is read (germio TASK-113).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class PadNameWatchTests {
#nullable enable

        [TestCase(false), TestCase(true), Description("The first frame reads, with a pad and with none")]
        public void Asks_FirstFrame_IsTrue(bool present) {
            Assert.That(new PadNameWatch().Asks(present: present, changed: false), Is.True);
        }

        [Test, Description("With no pad nothing is read after the first frame")]
        public void Asks_NoPad_IsFalseAfterTheFirst() {
            PadNameWatch watch = make(present: false, named: false);
            Assert.That(reads(watch: watch, present: false, frames: 600), Is.EqualTo(0));
        }

        [Test, Description("With a pad that has a name nothing is read after the first frame")]
        public void Asks_PadWithName_IsFalseAfterTheFirst() {
            PadNameWatch watch = make(present: true, named: true);
            Assert.That(reads(watch: watch, present: true, frames: 600), Is.EqualTo(0));
        }

        [Test, Description("A pad with no name is asked again each 30 frames, since the name may come late")]
        public void Asks_PadWithNoName_IsTrueEachThirtyFrames() {
            PadNameWatch watch = make(present: true, named: false);
            Assert.That(reads(watch: watch, present: true, frames: 29), Is.EqualTo(0));
            Assert.That(watch.Asks(present: true, changed: false), Is.True);
            watch.Take(named: true);
            Assert.That(reads(watch: watch, present: true, frames: 600), Is.EqualTo(0));
        }

        [Test, Description("A pad that comes, goes, or is another one is read at once")]
        public void Asks_AChange_IsTrueAtOnce() {
            PadNameWatch watch = make(present: false, named: false);
            Assert.That(watch.Asks(present: true, changed: true), Is.True, "a pad comes");
            watch.Take(named: true);
            Assert.That(watch.Asks(present: true, changed: true), Is.True, "another pad");
            watch.Take(named: true);
            Assert.That(watch.Asks(present: false, changed: false), Is.True, "the same pad is not there any more");
            watch.Take(named: false);
            Assert.That(watch.Asks(present: true, changed: false), Is.True, "it comes back");
        }

        [Test, Description("Named is what the last read gave")]
        public void Named_IsTheLastRead() {
            PadNameWatch watch = make(present: true, named: true);
            Assert.That(watch.Named, Is.True);
            watch.Take(named: false);
            Assert.That(watch.Named, Is.False);
        }

        [Test, Description("It makes nothing in memory")]
        public void Asks_MakesNothing() {
            PadNameWatch watch = make(present: true, named: false);
            reads(watch: watch, present: true, frames: 100);
            long before = GC.GetAllocatedBytesForCurrentThread();
            int count = reads(watch: watch, present: true, frames: 3000);
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
            Assert.That(count, Is.EqualTo(100));
        }

        static PadNameWatch make(bool present, bool named) {
            PadNameWatch watch = new();
            watch.Asks(present: present, changed: false);
            watch.Take(named: named);
            return watch;
        }

        static int reads(PadNameWatch watch, bool present, int frames) {
            int count = 0;
            for (int i = 0; i < frames; i++) {
                if (watch.Asks(present: present, changed: false)) {
                    count++;
                    // InputMapper gives back what it read, each time that it was asked to.
                    watch.Take(named: watch.Named);
                }
            }
            return count;
        }
    }
}
