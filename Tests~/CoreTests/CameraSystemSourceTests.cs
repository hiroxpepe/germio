// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.IO;
using NUnit.Framework;

namespace Germio.Tests.Core {
    /// <summary>
    /// Reads the text of `Scripts/Systems/CameraSystem.cs` and `Scripts/PieceBook.cs` (germio TASK-113),
    /// since those files need Unity to be built. A real run on the PC checks the rest.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CameraSystemSourceTests {
#nullable enable

        static readonly string SCRIPTS_DIR = Path.GetFullPath(
            Path.Combine(TestContext.CurrentContext.TestDirectory,
                         "../../../../../Scripts"));

        static readonly string BOOK = Path.Combine(SCRIPTS_DIR, "PieceBook.cs");

        string _text = "";

        [SetUp]
        public void SetUp() {
            _text = File.ReadAllText(path: Path.Combine(SCRIPTS_DIR, "Systems", "CameraSystem.cs"));
        }

        [TestCase(".materials"), TestCase("ToList("), TestCase("Like("), TestCase(".name")]
        [Description("Nothing that makes memory is in the fade of a wall")]
        public void Camera_MakesNoListAndReadsNoName(string word) {
            Assert.That(_text.Contains(word), Is.False, word);
        }

        [Test, Description("The fade takes the materials in a list that is made once, and does it as before")]
        public void Camera_FadesWithOneList() {
            Assert.That(_text.Contains("GetMaterials("), Is.True);
            Assert.That(_text.Contains("ToTransparent()"), Is.True);
            Assert.That(_text.Contains("ToOpaque()"), Is.True);
        }

        [Test, Description("The look ends when the button is not down, and does not wait for the one frame of its release (TASK-117)")]
        public void Camera_EndsTheLookByTheStateOfTheButton() {
            Assert.That(_text.Contains("X_Button.wasReleasedThisFrame"), Is.False, "a release that is not seen keeps the player in the look");
            Assert.That(_text.Contains("X_Button.isPressed"), Is.True);
        }

        [Test, Description("A look up or down ends before it goes over the head, so the world is never upside down")]
        public void Camera_DoesNotLookOverItsHead() {
            Assert.That(_text.Contains("_vertical_axis.transform.Rotate("), Is.False, "a turn with no end goes over the head");
            Assert.That(_text.Contains("Mathf.Clamp(value: _pitch + turn, min: -PITCH_MOST, max: PITCH_MOST)"), Is.True);
            Assert.That(_text.Contains("PITCH_MOST = 80.0f"), Is.True);
        }

        [Test, Description("The names are read in one place, before play")]
        public void PieceBook_ReadsTheNamesBeforePlay() {
            Assert.That(File.Exists(BOOK), Is.True, "Scripts/PieceBook.cs is not there");
            Assert.That(File.ReadAllText(path: BOOK).Contains("FindObjectsByType<Collider>("), Is.True);
            Assert.That(_text.Contains("PieceBook.ReadAll()"), Is.True);
        }
    }
}
