// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace Germio.Tests.Core {
    /// <summary>
    /// Reads the text of `Human_Extensions.cs` and `BodyShift.cs` (germio TASK-116), since those files need
    /// Unity to be built. A real run on the PC checks the rest.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class BodyShiftSourceTests {
#nullable enable

        static readonly string PLAYERS = Path.GetFullPath(
            Path.Combine(TestContext.CurrentContext.TestDirectory,
                         "../../../../../Scripts/Players"));

        [Test, Description("The three shifts of Freeze all go by the one place that looks for room")]
        public void Freeze_NeverPutsTheBodyWithNoLook() {
            string text = File.ReadAllText(path: Path.Combine(PLAYERS, "Human_Extensions.cs"));
            Assert.That(Regex.IsMatch(text, @"transform\.position\s*[+-]?=[^=]"), Is.False);
            Assert.That(Regex.Matches(text, @"BodyShift\.Go\(self: self, way: ").Count, Is.EqualTo(4));
        }

        [Test, Description("The look makes nothing in memory")]
        public void BodyShift_MakesNoList() {
            string text = File.ReadAllText(path: Path.Combine(PLAYERS, "BodyShift.cs"));
            Assert.That(text.Contains("OverlapBoxNonAlloc("), Is.True);
            Assert.That(text.Contains("ShiftRoom.Allows("), Is.True);
            Assert.That(Regex.IsMatch(text, @"OverlapBox\(|OverlapCapsule\(|GetComponents<Collider>\(\)"), Is.False);
        }
    }
}
