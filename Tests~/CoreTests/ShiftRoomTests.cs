// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using NUnit.Framework;
using Germio.Core;

namespace Germio.Tests.Core {
    /// <summary>
    /// A body that is shifted by force does not go into a thing (germio TASK-116).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class ShiftRoomTests {
#nullable enable

        [TestCase(0f, 0f, true), TestCase(0f, 0.02f, true), TestCase(0.01f, 0.02f, true)]
        [TestCase(0f, 0.03f, false), TestCase(0.05f, 0.06f, false)]
        [TestCase(0.10f, 0.08f, true), TestCase(0.10f, 0.10f, true)]
        [Description("It may touch a thing, and it may come out of one, but it does not go deeper")]
        public void Allows_NoGoingDeeper(float before, float after, bool want) {
            Assert.That(ShiftRoom.Allows(before: before, after: after), Is.EqualTo(want));
        }

        [TestCase(0.006f, 1), TestCase(0.03f, 1), TestCase(0.12f, 4), TestCase(0.24f, 8), TestCase(0f, 0)]
        [Description("A long shift is cut into short ones, so that no thin wall is stepped over")]
        public void Turns_AreShort(float far, int want) {
            Assert.That(ShiftRoom.Turns(far: far), Is.EqualTo(want));
        }

        [Test, Description("A shift that has no end is cut off")]
        public void Turns_HaveAMost() {
            Assert.That(ShiftRoom.Turns(far: 1000f), Is.EqualTo(ShiftRoom.MOST_TURNS));
            Assert.That(ShiftRoom.Turns(far: float.NaN), Is.EqualTo(0));
        }
    }
}
