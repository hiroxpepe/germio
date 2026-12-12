// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System;
using System.Linq;
using NUnit.Framework;

using Germio.Core;

namespace Germio.Tests.Core {
    /// <summary>
    /// Unit tests for <see cref="ButtonSet"/> (germio TASK-100). No Unity is
    /// needed at all.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class ButtonSetTests {

        static int placeOf(string name) => ButtonSet.IndexOf(name: name);

        static int bitOf(string name) => 1 << placeOf(name: name);

        [Test, Description("The names of the held buttons, in the order of NAMES, with + between them")]
        public void NamesOf_GivesTheHeldNamesInOrder() {
            Assert.That(ButtonSet.NamesOf(held: 0), Is.EqualTo(""));
            int held = (1 << ButtonSet.IndexOf(name: "up")) | (1 << ButtonSet.IndexOf(name: "y")) | (1 << ButtonSet.IndexOf(name: "b"));
            Assert.That(ButtonSet.NamesOf(held: held), Is.EqualTo("b+y+up"));
        }

        [Test, Description("The bit of up given: up reads held and pressed on this frame; down reads all three false")]
        public void Tick_BitOfUp_ReadsUpPressedAndDownFree() {
            var set = new ButtonSet();
            set.Tick(held: bitOf(name: "up"));

            Assert.That(set.Of(index: placeOf(name: "up")).isPressed, Is.True);
            Assert.That(set.Of(index: placeOf(name: "up")).wasPressedThisFrame, Is.True);
            Assert.That(set.Of(index: placeOf(name: "down")).isPressed, Is.False);
            Assert.That(set.Of(index: placeOf(name: "down")).wasPressedThisFrame, Is.False);
            Assert.That(set.Of(index: placeOf(name: "down")).wasReleasedThisFrame, Is.False);
        }

        [Test, Description("The same held value given twice: up is still held, but not pressed on this frame")]
        public void Tick_SameValueTwice_ReadsHeldButNotPressedAgain() {
            var set = new ButtonSet();
            set.Tick(held: bitOf(name: "up"));
            set.Tick(held: bitOf(name: "up"));

            Assert.That(set.Of(index: placeOf(name: "up")).isPressed, Is.True);
            Assert.That(set.Of(index: placeOf(name: "up")).wasPressedThisFrame, Is.False);
        }

        [Test, Description("The bit of up, then nothing held: up reads released on this frame")]
        public void Tick_BitOfUpThenNothing_ReadsUpReleased() {
            var set = new ButtonSet();
            set.Tick(held: bitOf(name: "up"));
            set.Tick(held: 0);

            Assert.That(set.Of(index: placeOf(name: "up")).wasReleasedThisFrame, Is.True);
            Assert.That(set.Of(index: placeOf(name: "up")).isPressed, Is.False);
        }

        [Test, Description("Count is 19; the 19 names are all different; select is at place 18; a name not there gives -1")]
        public void Count_IsNineteen_AndTheNamesAreInPlace() {
            var set = new ButtonSet();

            Assert.That(set.Count, Is.EqualTo(19));
            Assert.That(ButtonSet.NAMES.Length, Is.EqualTo(19));
            Assert.That(ButtonSet.NAMES.Distinct().Count(), Is.EqualTo(19));
            Assert.That(ButtonSet.IndexOf(name: "a"), Is.EqualTo(0));
            Assert.That(ButtonSet.IndexOf(name: "up"), Is.EqualTo(4));
            Assert.That(ButtonSet.IndexOf(name: "select"), Is.EqualTo(18));
            Assert.That(ButtonSet.IndexOf(name: "nothing"), Is.EqualTo(-1));
        }

        [Test, Description("A bit over 18 is not read: no error, and only a is held")]
        public void Tick_BitOverEighteen_IsNotRead() {
            var set = new ButtonSet();
            set.Tick(held: (1 << 19) | bitOf(name: "a"));

            Assert.That(set.Of(index: placeOf(name: "a")).isPressed, Is.True);
            for (int i = 1; i < ButtonSet.COUNT; i++) {
                Assert.That(set.Of(index: i).isPressed, Is.False, ButtonSet.NAMES[i]);
            }
        }

        [Test, Description("Of gives back the same button each time; 64 frames of Tick and reads make nothing new")]
        public void TickAndOf_SixtyFourFrames_MakeNothingNew() {
            var set = new ButtonSet();
            Assert.That(set.Of(index: 4), Is.SameAs(set.Of(index: 4)));
            // warm up (JIT)
            set.Tick(held: 1);
            bool read = set.Of(index: 0).isPressed;

            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 64; i++) {
                set.Tick(held: i * 7);
                read ^= set.Of(index: 4).isPressed;
                read ^= set.Of(index: 1).wasPressedThisFrame;
                read ^= set.Of(index: 17).wasReleasedThisFrame;
            }
            long after = GC.GetAllocatedBytesForCurrentThread();

            Assert.That(after - before, Is.EqualTo(0),
                "Tick and the reads are the hot path; they must make nothing new at all.");
            Assert.That(read || !read, Is.True);
        }
    }
}
