// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System;
using Germio.Core;
using NUnit.Framework;

namespace Germio.Tests.Core {
    /// <summary>
    /// The rule of the body on the ground (germio TASK-115). It has no Unity in it: how the rule is
    /// tied to the touches of Unity is checked on the PC.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class FootStateTests {
#nullable enable

        const float STEP = 0.02f;

        FootState _foot = new();

        [SetUp]
        public void SetUp() {
            _foot = new FootState();
        }

        /// <summary>A touch of a flat floor by a body that does not go up.</summary>
        bool floor(bool climbing = false) {
            return _foot.Touch(x: 0f, y: 1f, z: 0f, rise: 0f, climbing: climbing);
        }

        /// <summary>Ends the last touch, and then goes n steps with no touch.</summary>
        void air(int steps) {
            for (int i = 0; i < steps + 1; i++) {
                _foot.Step(seconds: STEP, sleeping: false);
            }
        }

        [Test, Description("A new body is in the air")]
        public void Grounded_AtTheStart_IsFalse() {
            Assert.That(_foot.Grounded, Is.False);
        }

        [Test, Description("The first touch of a floor is a landing, and the next touch of the step is not")]
        public void Touch_Floor_LandsOneTime() {
            Assert.That(floor(), Is.True);
            Assert.That(_foot.Grounded, Is.True);
            Assert.That(floor(), Is.False);
            Assert.That(_foot.Grounded, Is.True);
        }

        [Test, Description("The jump button puts the body in the air at once")]
        public void Leap_FromTheFloor_IsInTheAir() {
            floor();
            Assert.That(_foot.Grounded, Is.True);
            _foot.Leap();
            Assert.That(_foot.Grounded, Is.False);
        }

        [TestCase(5.8f)]
        [TestCase(4.6f)]
        [Description("A jump that meets the next floor while it goes up is not stopped (the bug that was seen)")]
        public void Touch_WhileGoingUp_IsNotTaken(float rise) {
            floor();
            Assert.That(_foot.Grounded, Is.True);
            _foot.Leap();
            Assert.That(_foot.Grounded, Is.False);
            Assert.That(_foot.Touch(x: 0.47f, y: 0.88f, z: 0f, rise: rise, climbing: false), Is.False);
            Assert.That(_foot.Grounded, Is.False);
        }

        [Test, Description("A jump whose head is held does not go up, so the floor under it is a landing")]
        public void Touch_AfterAJumpThatDidNotGoUp_Lands() {
            floor();
            _foot.Leap();
            Assert.That(floor(), Is.True);
            Assert.That(_foot.Grounded, Is.True);
        }

        [Test, Description("The most speed up seen at the end of a climb is a landing")]
        public void Touch_AtTheEndOfAClimb_Lands() {
            Assert.That(_foot.Touch(x: 0f, y: 1f, z: 0f, rise: 0.93f, climbing: false), Is.True);
        }

        [TestCase(1f, 0f)]
        [TestCase(0f, -1f)]
        [TestCase(0.835f, 0.55f)]
        [Description("A side, an under face, and one steep edge do not hold a body")]
        public void Touch_NotFromUnder_IsNotTaken(float x, float y) {
            Assert.That(_foot.Touch(x: x, y: y, z: 0f, rise: 0f, climbing: false), Is.False);
            Assert.That(_foot.Grounded, Is.False);
            Assert.That(floor(), Is.True, "the floor after it must still be a landing");
        }

        [Test, Description("Two edges, one on each side, hold a body between them")]
        public void Touch_TwoEdgesInOneStep_Lands() {
            _foot.Touch(x: 0.835f, y: 0.55f, z: 0f, rise: 0f, climbing: false);
            Assert.That(_foot.Touch(x: -0.835f, y: 0.55f, z: 0f, rise: 0f, climbing: false), Is.True);
            Assert.That(_foot.Grounded, Is.True);
        }

        [Test, Description("Two edges in two steps do not hold it, and in one step they do")]
        public void Touch_TwoEdgesInTwoSteps_IsNotTaken() {
            _foot.Touch(x: 0.835f, y: 0.55f, z: 0f, rise: 0f, climbing: false);
            _foot.Step(seconds: STEP, sleeping: false);
            Assert.That(_foot.Touch(x: -0.835f, y: 0.55f, z: 0f, rise: 0f, climbing: false), Is.False);
            Assert.That(_foot.Touch(x: 0.835f, y: 0.55f, z: 0f, rise: 0f, climbing: false), Is.True);
        }

        [Test, Description("Two walls do not hold a body, and a floor between them does")]
        public void Touch_TwoWallsInOneStep_IsNotTaken() {
            _foot.Touch(x: 1f, y: 0f, z: 0f, rise: 0f, climbing: false);
            Assert.That(_foot.Touch(x: -1f, y: 0f, z: 0f, rise: 0f, climbing: false), Is.False);
            Assert.That(_foot.Grounded, Is.False);
            Assert.That(floor(), Is.True);
        }

        [TestCase(4, true)]
        [TestCase(7, false)]
        [Description("0.08 seconds with no touch is on the ground still, and 0.14 seconds is in the air")]
        public void Step_WithNoTouch_KeepsForAShortTime(int steps, bool grounded) {
            floor();
            Assert.That(_foot.Grounded, Is.True);
            air(steps: steps);
            Assert.That(_foot.Grounded, Is.EqualTo(grounded));
        }

        [TestCase(3, false)]
        [TestCase(7, true)]
        [Description("A short time off the floor is no landing, and a long one is")]
        public void Touch_AfterTheAir_LandsOnlyAfterALongTime(int steps, bool landed) {
            floor();
            air(steps: steps);
            Assert.That(floor(), Is.EqualTo(landed));
            Assert.That(_foot.Grounded, Is.True);
        }

        [Test, Description("A touch puts the time with no touch back to nothing")]
        public void Step_AfterANewTouch_CountsFromNothing() {
            floor();
            air(steps: 4);
            floor();
            air(steps: 4);
            Assert.That(_foot.Grounded, Is.True);
        }

        [Test, Description("A body that sleeps gets no touch, and is still on the ground")]
        public void Step_Asleep_ChangesNothing() {
            floor();
            for (int i = 0; i < 50; i++) {
                _foot.Step(seconds: STEP, sleeping: true);
            }
            Assert.That(_foot.Grounded, Is.True);
        }

        [Test, Description("In the air, a climb takes no touch, so the landing comes after its end")]
        public void Touch_ClimbingInTheAir_LandsAfterTheClimb() {
            Assert.That(floor(climbing: true), Is.False);
            Assert.That(_foot.Grounded, Is.False);
            Assert.That(floor(), Is.True);
        }

        [Test, Description("At the foot of a face, a climb that has not gone up is on the ground")]
        public void Touch_ClimbingOnTheFloor_IsOnTheGround() {
            floor();
            for (int i = 0; i < 50; i++) {
                _foot.Step(seconds: STEP, sleeping: false);
                Assert.That(floor(climbing: true), Is.False);
                Assert.That(_foot.Grounded, Is.True);
            }
        }

        [Test, Description("The three calls make nothing (zero GC)")]
        public void AllCalls_MakeNothing() {
            floor();
            Assert.That(_foot.Grounded, Is.True);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 1000; i++) {
                _foot.Step(seconds: STEP, sleeping: false);
                _foot.Touch(x: 0f, y: 1f, z: 0f, rise: 0f, climbing: false);
                _foot.Leap();
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }
    }
}
