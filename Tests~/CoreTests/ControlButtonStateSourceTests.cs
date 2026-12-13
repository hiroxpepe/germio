// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace Germio.Tests.Core {
    /// <summary>
    /// Reads the text of `Scripts/ControlButtonState.cs` (germio TASK-112, fourth step),
    /// since that file needs Unity to be built. A real run on the PC checks the rest.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class ControlButtonStateSourceTests {
#nullable enable

        static readonly string SCRIPTS_DIR = Path.GetFullPath(
            Path.Combine(TestContext.CurrentContext.TestDirectory,
                         "../../../../../Scripts"));

        static readonly string[] NAMES = { "isPressed", "wasPressedThisFrame", "wasReleasedThisFrame" };

        string _text = "";

        [SetUp]
        public void SetUp() {
            _text = File.ReadAllText(path: Path.Combine(SCRIPTS_DIR, "ControlButtonState.cs"));
        }

        [Test, Description("each of the three names checks the device is added before it reads the control (TASK-112)")]
        public void EachName_ChecksTheDeviceIsAdded_BeforeItReads() {
            foreach (string name in NAMES) {
                string pattern = @"bool IButtonState\." + name + @" => _control is not null && _control\.device\.added && _control\." + name + ";";
                Assert.That(Regex.IsMatch(_text, pattern), Is.True, name + " does not check the device before it reads");
            }
        }

        [Test, Description("the text that says no guard is put in is gone (TASK-112)")]
        public void TheTextOfNoGuard_IsGone() {
            Assert.That(_text.Contains("No guard is put in"), Is.False, "the old text is still there");
        }

        [Test, Description("no line of code makes anything, so the check keeps zero GC (TASK-112)")]
        public void NoLineOfCode_MakesAnything() {
            Assert.That(Regex.IsMatch(_text, @"^\s*[^/\s].*\bnew\b", RegexOptions.Multiline), Is.False, "a line of code holds new");
        }
    }
}
