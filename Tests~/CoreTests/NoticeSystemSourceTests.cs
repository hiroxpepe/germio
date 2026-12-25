// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System;
using System.IO;
using NUnit.Framework;

namespace Germio.Tests.Core {
    /// <summary>
    /// Reads the text of `Scripts/Systems/NoticeSystem.cs` (germio TASK-113), since that file needs Unity to be
    /// built. A real run on the PC checks the rest.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class NoticeSystemSourceTests {
#nullable enable

        string _text = "";

        [SetUp]
        public void SetUp() {
            _text = File.ReadAllText(path: Path.GetFullPath(
                Path.Combine(TestContext.CurrentContext.TestDirectory,
                             "../../../../../Scripts/Systems/NoticeSystem.cs")));
        }

        [Test, Description("The text of the mode is made only when the mode is another one")]
        public void ModeText_IsMadeOnlyWhenTheModeChanges() {
            string body = bodyOf(name: "void updateGameStatus()");
            int look = body.IndexOf("if (_mode_told && mode == _mode_shown) { return; }", StringComparison.Ordinal);
            Assert.That(look, Is.GreaterThan(0));
            Assert.That(look, Is.LessThan(body.IndexOf("ModeText.text =", StringComparison.Ordinal)));
            Assert.That(body.Contains("_mode_shown = mode;"), Is.True);
            Assert.That(body.Contains("_mode_told = true;"), Is.True);
        }

        [Test, Description("The text of the rate is made only when it is seen")]
        public void FpsText_IsMadeOnlyWhenItIsSeen() {
            string body = bodyOf(name: "void updateFpsStatus()");
            int look = body.IndexOf("if (FpsText.isActiveAndEnabled) {", StringComparison.Ordinal);
            Assert.That(look, Is.GreaterThan(0));
            Assert.That(look, Is.LessThan(body.IndexOf("ToString(", StringComparison.Ordinal)));
            Assert.That(body.LastIndexOf("_frame_count = 0;", StringComparison.Ordinal), Is.GreaterThan(look));
        }

        string bodyOf(string name) {
            int from = _text.IndexOf(name, StringComparison.Ordinal);
            Assert.That(from, Is.GreaterThan(0), name);
            int to = _text.IndexOf("/// <summary>", from, StringComparison.Ordinal);
            return to < 0 ? _text.Substring(from) : _text.Substring(from, to - from);
        }
    }
}
