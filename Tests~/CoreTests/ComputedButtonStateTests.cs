// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using NUnit.Framework;

using Germio.Core;

namespace Germio.Tests.Core {
    /// <summary>
    /// Unit tests for <see cref="ComputedButtonState"/> (germio TASK-070,
    /// docs/npc_input_compat_checklist.md). No Unity is needed at all.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class ComputedButtonStateTests {

        [Test, Description("Held false, then true: pressed, pressed on this frame, not released")]
        public void Tick_FalseThenTrue_ReadsPressedOnThisFrame() {
            var button = new ComputedButtonState();
            IButtonState state = button;
            button.Tick(held: false);
            button.Tick(held: true);

            Assert.That(state.isPressed, Is.True);
            Assert.That(state.wasPressedThisFrame, Is.True);
            Assert.That(state.wasReleasedThisFrame, Is.False);
        }

        [Test, Description("Held true two frames running: only the first true frame reads pressed on this frame")]
        public void Tick_TrueThenTrue_ReadsPressedOnlyOnTheFirstFrame() {
            var button = new ComputedButtonState();
            IButtonState state = button;
            button.Tick(held: true);
            button.Tick(held: true);

            Assert.That(state.isPressed, Is.True);
            Assert.That(state.wasPressedThisFrame, Is.False);
        }

        [Test, Description("Held true, then false: released on that one frame, and not pressed")]
        public void Tick_TrueThenFalse_ReadsReleasedOnThisFrame() {
            var button = new ComputedButtonState();
            IButtonState state = button;
            button.Tick(held: true);
            button.Tick(held: false);

            Assert.That(state.wasReleasedThisFrame, Is.True);
            Assert.That(state.isPressed, Is.False);
        }

        [Test, Description("Held false, then false: all three answers read false")]
        public void Tick_FalseThenFalse_ReadsAllThreeFalse() {
            var button = new ComputedButtonState();
            IButtonState state = button;
            button.Tick(held: false);
            button.Tick(held: false);

            Assert.That(state.isPressed, Is.False);
            Assert.That(state.wasPressedThisFrame, Is.False);
            Assert.That(state.wasReleasedThisFrame, Is.False);
        }

        [Test, Description("Tick given the same held value twice in one frame: the second call reads no change")]
        public void Tick_SameValueTwiceInOneFrame_SecondCallReadsNoChange() {
            var button = new ComputedButtonState();
            IButtonState state = button;
            button.Tick(held: false);
            button.Tick(held: true);
            button.Tick(held: true);

            Assert.That(state.isPressed, Is.True);
            Assert.That(state.wasPressedThisFrame, Is.False);
            Assert.That(state.wasReleasedThisFrame, Is.False);
        }

        [Test, Description("64 frames of Tick and reads make nothing new at all")]
        public void Tick_SixtyFourFrames_MakesNothingNew() {
            var button = new ComputedButtonState();
            IButtonState state = button;
            // warm up (JIT)
            button.Tick(held: true);
            bool read = state.isPressed || state.wasPressedThisFrame || state.wasReleasedThisFrame;

            long before = System.GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 64; i++) {
                button.Tick(held: (i % 3) == 0);
                read ^= state.isPressed;
                read ^= state.wasPressedThisFrame;
                read ^= state.wasReleasedThisFrame;
            }
            long after = System.GC.GetAllocatedBytesForCurrentThread();

            Assert.That(after - before, Is.EqualTo(0),
                "Tick and the three reads are the hot path; they must make nothing new at all.");
            Assert.That(read || !read, Is.True);
        }
    }
}
