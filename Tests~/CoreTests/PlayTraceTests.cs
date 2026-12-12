// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Germio.Core;

namespace Germio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The trace of a play by the master, one line a frame (TASK-110).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class PlayTraceTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The line of a frame

        [Test, Description("One line of a frame: the parts kept apart by a tab, numbers with 3 places")]
        public void Of_GivesThePartsOfAFrame() {
            string line = PlayTraceLine.Of(frame: 12, time: 0.2, held: 1 << ButtonSet.IndexOf(name: "up"), x: 1f, y: 0.5f, z: -2f, way: 90f, speed_x: 0f, speed_y: 0f, speed_z: 3.25f, grounded: true, climbing: false, pushing: false, facing: false, under: "Ground_1", camera_way: 45f);
            Assert.That(line, Is.EqualTo("12\t0.200\tup\t1.000\t0.500\t-2.000\t90.000\t0.000\t0.000\t3.250\t1\t0\t0\t0\tGround_1\t45.000"));
        }

        [Test, Description("The first line has as many parts as a line, and starts with frame")]
        public void HEAD_HasThePartsOfALine() {
            Assert.That(PlayTraceLine.HEAD.Split('\t').Length, Is.EqualTo(16));
            Assert.That(PlayTraceLine.HEAD.StartsWith("frame"), Is.True);
        }
    }
}
