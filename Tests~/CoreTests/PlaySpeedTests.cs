// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System;
using NUnit.Framework;

using Germio.Core;

namespace Germio.Tests.Core {
    /// <summary>
    /// Unit tests for <see cref="PlaySpeedMeter"/> (germio TASK-105). No Unity is needed at all.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class PlaySpeedTests {
#nullable enable

        const double FRAME = 1.0 / 120;

        static PlaySpeedMeter run(double real_seconds, int frames) {
            var meter = new PlaySpeedMeter(frame_seconds: FRAME);
            for (int i = 0; i < frames; i++) {
                meter.Add(real_seconds: real_seconds);
            }
            return meter;
        }

        [Test]
        public void New_HasNothing() {
            var meter = new PlaySpeedMeter(frame_seconds: FRAME);
            Assert.That(meter.Frames, Is.EqualTo(0));
            Assert.That(meter.RealSeconds, Is.EqualTo(0));
            Assert.That(meter.SlowFrames, Is.EqualTo(0));
            Assert.That(meter.Speed, Is.EqualTo(0));
        }

        [Test]
        public void Add_FramesOfTheirOwnTime_GiveTheNormalSpeed() {
            PlaySpeedMeter meter = run(real_seconds: FRAME, frames: 120);
            Assert.That(meter.Speed, Is.EqualTo(1).Within(1e-9));
            Assert.That(meter.SlowFrames, Is.EqualTo(0));
        }

        [Test]
        public void Add_FramesOfTwoTimes_GiveHalfTheSpeed() {
            PlaySpeedMeter meter = run(real_seconds: 1.0 / 60, frames: 120);
            Assert.That(meter.Speed, Is.EqualTo(0.5).Within(1e-9));
            Assert.That(meter.SlowFrames, Is.EqualTo(120));
        }

        [Test]
        public void Add_FramesOfHalfTheTime_GiveTwoTimesTheSpeed() {
            PlaySpeedMeter meter = run(real_seconds: 1.0 / 240, frames: 120);
            Assert.That(meter.Speed, Is.EqualTo(2).Within(1e-9));
            Assert.That(meter.SlowFrames, Is.EqualTo(0));
        }

        [Test]
        public void Add_OnlyAFrameOverSlow_IsSlow() {
            var meter = new PlaySpeedMeter(frame_seconds: FRAME);
            meter.Add(real_seconds: FRAME);
            meter.Add(real_seconds: FRAME * PlaySpeedMeter.SLOW);
            meter.Add(real_seconds: FRAME * 1.6);
            Assert.That(meter.SlowFrames, Is.EqualTo(1));
        }

        [Test]
        public void ToLine_GivesTheNumbersWithAPoint() {
            var meter = new PlaySpeedMeter(frame_seconds: FRAME);
            meter.Add(real_seconds: 0.01);
            meter.Add(real_seconds: 0.04);
            Assert.That(meter.ToLine(), Is.EqualTo("frames=2 real_seconds=0.050 speed=0.33 slow_frames=1"));
        }

        [Test]
        public void Add_MakesNoBytes() {
            var meter = new PlaySpeedMeter(frame_seconds: FRAME);
            meter.Add(real_seconds: FRAME);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 64; i++) {
                meter.Add(real_seconds: FRAME);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }
    }
}
