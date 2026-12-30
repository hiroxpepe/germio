// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.IO;
using NUnit.Framework;

using Germio.Core;

namespace Germio.Tests.Core {
    /// <summary>
    /// A body is not pushed the way it cannot go (germio TASK-121).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class WallPushTests {
        static readonly string HUMAN = Path.GetFullPath(path: Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../Scripts/Players/Human.cs"));

        // The wall is to the north, so it looks to the south.
        static WallPush atWall(float up = 0f) {
            var push = new WallPush();
            push.Touch(x: 0f, y: up, z: -1f);
            push.Step(sleeping: false);
            return push;
        }

        // 0 is straight at the wall, and 90 is along it to the east.
        static (float X, float Z) way(float angle) => ((float) Math.Sin(angle * Math.PI / 180), (float) Math.Cos(angle * Math.PI / 180));

        static void isNear((float X, float Z) real, float x, float z) {
            Assert.That(real.X, Is.EqualTo(x).Within(0.001f));
            Assert.That(real.Z, Is.EqualTo(z).Within(0.001f));
        }

        [TestCase(0f), TestCase(30f), TestCase(90f), TestCase(200f)]
        public void Go_WithNoWall_IsAsItWas(float angle) {
            (float x, float z) = way(angle: angle);
            Assert.That(new WallPush().Go(x: x, z: z), Is.EqualTo((x, z)));
        }

        [TestCase(0f), TestCase(5f), TestCase(-5f), TestCase(30.9f), TestCase(-30.9f)]
        public void Go_AtAWall_IsNothing_WhenItIsNearToStraight(float angle) {
            (float x, float z) = way(angle: angle);
            isNear(real: atWall().Go(x: x, z: z), x: 0f, z: 0f);
        }

        [TestCase(32f), TestCase(-45f), TestCase(80f)]
        public void Go_AtAWall_KeepsOnlyThePartAlongIt_WhenItIsMoreThanThat(float angle) {
            (float x, float z) = way(angle: angle);
            isNear(real: atWall().Go(x: x, z: z), x: x, z: 0f);
        }

        [TestCase(90f), TestCase(120f), TestCase(180f)]
        public void Go_AlongAWall_OrOffIt_IsAsItWas(float angle) {
            (float x, float z) = way(angle: angle);
            isNear(real: atWall().Go(x: x, z: z), x: x, z: z);
        }

        [TestCase(45f, 0f, 0.7071f)]
        [TestCase(45f, 2.2f, 0.0545f)]
        [TestCase(45f, 2.4f, 0f)]
        [TestCase(-45f, 2.4f, -0.7071f)]
        [Description("Along a wall a body goes no faster than the part of its way that is along it, and not over it in one step")]
        public void Go_AlongAWall_EndsAtItsPartOfTheSpeed(float angle, float speed, float pushed) {
            (float x, float z) = way(angle: angle);
            isNear(real: atWall().Go(x: x, z: z, speed_x: speed, speed_z: 0f, most: 3.25f, gain: 1.8f), x: pushed, z: 0f);
        }

        [Test]
        public void Go_WithNoWall_DoesNotLookAtTheSpeed() {
            Assert.That(new WallPush().Go(x: 1f, z: 0f, speed_x: 9f, speed_z: 0f, most: 3.25f, gain: 1.8f), Is.EqualTo((1f, 0f)));
        }

        // A long wall is made of parts. The numbers are from the log of a play on 2026-12-28: at the line between two parts the body was thrown off by 0.716 m in a second.
        [TestCase(0.716f, 2.913f, 0f, 2.913f)]
        [TestCase(0f, 2.913f, 0f, 2.913f)]
        [TestCase(-0.5f, 2.913f, -0.5f, 2.913f)]
        public void Hold_TakesAwayWhatThrowsTheBodyOff_WhileItIsPushedAtTheWall(float x, float z, float kept_x, float kept_z) {
            var push = new WallPush();
            push.Touch(x: 1f, y: 0f, z: 0f);
            push.Step(sleeping: false);
            push.Touch(x: 0.908f, y: 0f, z: -0.418f);
            push.Step(sleeping: false);
            isNear(real: push.Hold(x: -0.731f, z: 0.682f, speed_x: x, speed_z: z, most: 9f), x: kept_x, z: kept_z);
        }

        // From the log of a leap at a wall, 30 degrees off: with no push at all the body still went to the side by 3 m in a second.
        [TestCase(300.6f, -0.659f, 3.083f, -0.659f, 0f)]
        [TestCase(277.1f, 0f, 0.428f, 0f, 0f)]
        [TestCase(336.6f, 0f, 4.267f, 0f, 2.983f)]
        [TestCase(336.6f, 0f, 2.615f, 0f, 2.615f)]
        public void Hold_LetsNoSpeedToTheSideBeMoreThanThePush(float yaw, float x, float z, float kept_x, float kept_z) {
            var push = new WallPush();
            push.Touch(x: 1f, y: 0f, z: 0f);
            push.Step(sleeping: false);
            (float way_x, float way_z) = way(angle: yaw);
            isNear(real: push.Hold(x: way_x, z: way_z, speed_x: x, speed_z: z, most: 3.25f), x: kept_x, z: kept_z);
        }

        [TestCase(0.731f, 0.682f)]
        [TestCase(0f, 0f)]
        public void Hold_DoesNothing_WhenTheBodyGoesOffByItself(float x, float z) {
            var push = new WallPush();
            push.Touch(x: 1f, y: 0f, z: 0f);
            push.Step(sleeping: false);
            push.Step(sleeping: false);
            isNear(real: push.Hold(x: x, z: z, speed_x: 2f, speed_z: 1f, most: 9f), x: 2f, z: 1f);
        }

        [Test, Description("The slanted touch at the line between two parts is the same wall, so it does not push the body off")]
        public void Touch_AtTheLineBetweenTwoParts_IsTheSameWall() {
            var push = new WallPush();
            push.Touch(x: 1f, y: 0f, z: 0f);
            push.Step(sleeping: false);
            push.Touch(x: 0.908f, y: 0f, z: -0.418f);
            push.Step(sleeping: false);
            isNear(real: push.Go(x: -0.731f, z: 0.682f), x: 0f, z: 0.682f);
        }

        // From the log of a play: a leap at a wall, 42 degrees off, went from 0.14 to 2.17 m in a second to the side.
        [TestCase(42f, true, 0f)]
        [TestCase(-50f, true, 0f)]
        [TestCase(59f, true, 0f)]
        [TestCase(74f, true, 0.9613f)]
        [TestCase(42f, false, 0.6691f)]
        [Description("In the air a body at a wall is not sent to the side, if it does not go nearly along it. On the floor it goes along the wall")]
        public void Go_InTheAir_IsNothing_UpTo60Degrees(float angle, bool flies, float left) {
            WallPush push = atWall();
            push.Flies = flies;
            (float x, float z) = way(angle: angle);
            isNear(real: push.Go(x: x, z: z), x: left, z: 0f);
            (float speed_x, _) = push.Hold(x: x, z: z, speed_x: 3f, speed_z: 0f, most: 3.25f);
            Assert.That(speed_x, Is.EqualTo(Math.Min(3f, 3.25f * left)).Within(0.001f));
        }

        [Test, Description("The east and the north are shut")]
        public void Go_InACorner_IsNothing() {
            var push = new WallPush();
            push.Touch(x: 0f, y: 0f, z: -1f);
            push.Touch(x: -1f, y: 0f, z: 0f);
            push.Step(sleeping: false);
            (float x, float z) = way(angle: 45f);
            isNear(real: push.Go(x: x, z: z), x: 0f, z: 0f);
        }

        [TestCase(0.3f), TestCase(1f), TestCase(-0.5f)]
        [Description("The round foot at an edge, a floor, and the head at a roof are no wall")]
        public void Touch_ThatIsNotStraightUp_IsNoWall(float up) {
            WallPush push = atWall(up: up);
            Assert.That(push.On, Is.False);
            isNear(real: push.Go(x: 0f, z: 1f), x: 0f, z: 1f);
        }

        [Test, Description("What is touched is read again in each step. Only a body that sleeps is told of nothing, and is still there")]
        public void Step_ForgetsTheWall_ButNotOfABodyThatSleeps() {
            WallPush push = atWall();
            push.Step(sleeping: true);
            Assert.That(push.On, Is.True);
            push.Step(sleeping: false);
            Assert.That(push.On, Is.False);
        }

        [Test]
        public void ItMakesNothingInMemory() {
            var push = new WallPush();
            void turn() {
                for (int i = 0; i < 10; i++) {
                    push.Touch(x: 0f, y: 0f, z: -1f);
                }
                push.Step(sleeping: false);
                push.Hold(x: 0.7f, z: 0.7f, speed_x: 1f, speed_z: 1f, most: 3.25f);
                push.Go(x: 0.7f, z: 0.7f);
            }
            turn();
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 10000; i++) {
                turn();
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        [Test]
        public void Human_IsPushedOnlyByIt() {
            string text = File.ReadAllText(HUMAN);
            Assert.That(text, Does.Not.Contain("force: transform.forward").And.Not.Contain("force: -transform.forward"));
            Assert.That(text.Split("rb.AddForce(force: open(way:").Length - 1, Is.EqualTo(3));
        }
    }
}
