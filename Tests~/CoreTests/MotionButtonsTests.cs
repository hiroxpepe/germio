// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System;
using NUnit.Framework;

using Germio.Core;

namespace Germio.Tests.Core {
    /// <summary>
    /// Unit tests for <see cref="MotionButtons"/> (germio TASK-107). No Unity is needed at all.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class MotionButtonsTests {
#nullable enable

        static int bits(params string[] names) {
            int held = 0;
            foreach (string name in names) {
                held |= 1 << ButtonSet.IndexOf(name: name);
            }
            return held;
        }

        [Test]
        public void Next_Run_HoldsUpAndY() {
            Assert.That(new MotionButtons().Next(motion: "run", turn: 0f), Is.EqualTo(bits("up", "y")));
        }

        [Test]
        public void Next_OtherMotions_HoldTheirButtons() {
            Assert.That(new MotionButtons().Next(motion: "walk", turn: 0f), Is.EqualTo(bits("up")));
            Assert.That(new MotionButtons().Next(motion: "backward", turn: 0f), Is.EqualTo(bits("down")));
            Assert.That(new MotionButtons().Next(motion: "idle", turn: 0f), Is.EqualTo(0));
            Assert.That(new MotionButtons().Next(motion: "fly", turn: 0f), Is.EqualTo(0));
        }

        [Test]
        public void Next_ATurn_HoldsRightOrLeftOverTurnNear() {
            Assert.That(new MotionButtons().Next(motion: "run", turn: 20f), Is.EqualTo(bits("up", "y", "right")));
            Assert.That(new MotionButtons().Next(motion: "run", turn: -20f), Is.EqualTo(bits("up", "y", "left")));
            Assert.That(new MotionButtons().Next(motion: "run", turn: 4f), Is.EqualTo(bits("up", "y")));
        }

        [Test]
        public void Next_AJump_HoldsBForJumpHoldFrames() {
            var buttons = new MotionButtons();
            int b = bits("b");
            Assert.That(buttons.Next(motion: "jump", turn: 0f) & b, Is.EqualTo(b));
            for (int i = 1; i < MotionButtons.JUMP_HOLD; i++) {
                Assert.That(buttons.Next(motion: "run", turn: 0f) & b, Is.EqualTo(b), "frame " + i);
            }
            Assert.That(buttons.Next(motion: "run", turn: 0f), Is.EqualTo(bits("up", "y")));
        }

        [Test]
        public void Next_StopAfterAJump_HoldsNothing() {
            var buttons = new MotionButtons();
            buttons.Next(motion: "jump", turn: 0f);
            Assert.That(buttons.Next(motion: "stop", turn: 0f), Is.EqualTo(0));
        }

        [Test]
        public void Next_AbortJump_LetsBGo() {
            var buttons = new MotionButtons();
            buttons.Next(motion: "run", turn: 0f);
            buttons.Next(motion: "jump", turn: 0f);
            Assert.That(buttons.Next(motion: "abort_jump", turn: 0f), Is.EqualTo(bits("up", "y")));
        }

        [Test]
        public void Next_MakesNoBytes() {
            var buttons = new MotionButtons();
            buttons.Next(motion: "run", turn: 0f);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 64; i++) {
                buttons.Next(motion: (i % 2 == 0) ? "run" : "jump", turn: (i % 3) - 1f);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        [Test]
        public void Next_AJumpAfterAWalk_IsAWalkJump() {
            var buttons = new MotionButtons();
            buttons.Next(motion: "walk", turn: 0f);
            Assert.That(buttons.Next(motion: "jump", turn: 0f), Is.EqualTo(bits("up", "b")));
        }

        [Test]
        public void Next_IdleInAJump_KeepsB() {
            var buttons = new MotionButtons();
            buttons.Next(motion: "jump", turn: 0f);
            Assert.That(buttons.Next(motion: "idle", turn: 0f), Is.EqualTo(bits("b")));
        }
    }
}
