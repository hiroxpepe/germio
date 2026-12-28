// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.IO;
using NUnit.Framework;

using Germio.Core;

namespace Germio.Tests.Core {
    /// <summary>
    /// A body begins and ends a turn bit by bit, when a game asks for it (germio TASK-122).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class TurnStepTests {
        const float TOP = 120f, STEP = 0.02f;

        static readonly string HUMAN = Path.GetFullPath(path: Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../Scripts/Players/Human.cs"));

        static float go(float now, float to, float start, float end, int steps) {
            for (int i = 0; i < steps; i++) {
                now = TurnStep.Go(now: now, to: to, top: TOP, start: start, end: end, seconds: STEP);
            }
            return now;
        }

        [TestCase(0f, 120f)]
        [TestCase(120f, 0f)]
        [TestCase(120f, -120f)]
        [Description("With 0 for both times it is as it was: at once")]
        public void Go_WithNoTimes_IsAtOnce(float now, float to) {
            Assert.That(go(now: now, to: to, start: 0f, end: 0f, steps: 1), Is.EqualTo(to));
        }

        [TestCase(1, 20f)]
        [TestCase(3, 60f)]
        [TestCase(6, 120f)]
        [TestCase(50, 120f)]
        public void Go_ComesToTheTop_InTheTimeOfTheStart(int steps, float expected) {
            Assert.That(go(now: 0f, to: TOP, start: 0.12f, end: 0.08f, steps: steps), Is.EqualTo(expected).Within(0.01f));
            Assert.That(go(now: 0f, to: -TOP, start: 0.12f, end: 0.08f, steps: steps), Is.EqualTo(-expected).Within(0.01f));
        }

        [TestCase(1, 90f)]
        [TestCase(4, 0f)]
        [TestCase(9, 0f)]
        public void Go_ComesToRest_InTheTimeOfTheEnd(int steps, float expected) {
            Assert.That(go(now: TOP, to: 0f, start: 0.12f, end: 0.08f, steps: steps), Is.EqualTo(expected).Within(0.01f));
        }

        [Test, Description("To the other side it first comes to rest")]
        public void Go_ToTheOtherSide_TakesBothTimes() {
            Assert.That(go(now: TOP, to: -TOP, start: 0.12f, end: 0.08f, steps: 4), Is.EqualTo(0f).Within(0.01f));
            Assert.That(go(now: TOP, to: -TOP, start: 0.12f, end: 0.08f, steps: 10), Is.EqualTo(-TOP).Within(0.01f));
        }

        [Test]
        public void Go_StandsStill_WhenTheTimeDoes() {
            Assert.That(TurnStep.Go(now: 50f, to: TOP, top: TOP, start: 0.12f, end: 0.08f, seconds: 0f), Is.EqualTo(50f));
        }

        [Test]
        public void Go_TakesNoMemory() {
            long before = GC.GetAllocatedBytesForCurrentThread();
            float now = go(now: 0f, to: TOP, start: 0.12f, end: 0.08f, steps: 10000);
            Assert.That((GC.GetAllocatedBytesForCurrentThread() - before, now), Is.EqualTo((0L, TOP)));
        }

        [Test, Description("A game that asks for nothing turns as before, and in the air every game does")]
        public void Human_GivesTheTimes_OnlyOnTheGround() {
            string text = File.ReadAllText(path: HUMAN);
            Assert.That(text, Does.Contain("protected virtual float TurnStart { get => 0f; }"));
            Assert.That(text, Does.Contain("protected virtual float TurnEnd { get => 0f; }"));
            Assert.That(text, Does.Contain("start: DoUpdate.Grounded ? TurnStart : 0f"));
            Assert.That(text, Does.Contain("end: DoUpdate.Grounded ? TurnEnd : 0f"));
        }
    }
}
