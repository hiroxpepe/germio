// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace Germio.Tests.Core {
    /// <summary>
    /// Reads the text of `Scripts/InputMapper.cs` (germio TASK-100), since
    /// that file needs Unity to be built. A real run on the PC checks the
    /// rest.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class InputMapperSourceTests {
#nullable enable

        static readonly string SCRIPTS_DIR = Path.GetFullPath(
            Path.Combine(TestContext.CurrentContext.TestDirectory,
                         "../../../../../Scripts"));

        static readonly string[] FIELD_NAMES = {
            "A_Button", "B_Button", "X_Button", "Y_Button", "Up_Button", "Down_Button", "Left_Button", "Right_Button",
            "Left1_Button", "Right1_Button", "Left2_Button", "Right2_Button",
            "RightStick_Up_Button", "RightStick_Down_Button", "RightStick_Left_Button", "RightStick_Right_Button", "RightStick_Button",
            "Start_Button", "Select_Button"
        };

        string _text = "";

        [SetUp]
        public void SetUp() {
            _text = File.ReadAllText(path: Path.Combine(SCRIPTS_DIR, "InputMapper.cs"));
        }

        /// <summary>The body of mapGamepad(), from its name to the end of the file.</summary>
        string mapGamepadBody() {
            int at = _text.IndexOf("void mapGamepad()");
            Assert.That(at, Is.GreaterThanOrEqualTo(0), "mapGamepad() is not found");
            return _text.Substring(at);
        }

        [Test, Description("No field is of type ButtonControl, and the 19 fields are declared as IButtonState")]
        public void Fields_AreIButtonState_AndNoneIsButtonControl() {
            Assert.That(Regex.IsMatch(_text, @"protected\s+ButtonControl\b"), Is.False,
                "a field is still of type ButtonControl");
            var declared = Regex.Matches(_text, @"protected\s+IButtonState\s+([^;]+);");
            string all = "";
            foreach (Match one in declared) {
                all += one.Groups[1].Value + ",";
            }
            foreach (string name in FIELD_NAMES) {
                Assert.That(Regex.IsMatch(all, @"\b" + name + @"\b"), Is.True, name + " is not an IButtonState field");
            }
        }

        [Test, Description("mapGamepad() puts no value into the 19 fields, and UseButtonSet is there")]
        public void MapGamepad_PutsNoValueIntoTheFields_AndUseButtonSetIsThere() {
            string body = mapGamepadBody();
            foreach (string name in FIELD_NAMES) {
                Assert.That(Regex.IsMatch(body, @"\b" + name + @"\s*=[^=]"), Is.False,
                    "mapGamepad() still puts a value into " + name);
            }
            Assert.That(_text.Contains("public void UseButtonSet(ButtonSet? set)"), Is.True,
                "UseButtonSet(ButtonSet? set) is not found");
        }

        [Test, Description("mapGamepad() asks PadPick.Of for the source (TASK-112)")]
        public void MapGamepad_AsksPadPick() {
            Assert.That(mapGamepadBody().Contains("PadPick.Of("), Is.True, "mapGamepad() does not call PadPick.Of(");
        }

        [Test, Description("mapGamepad() asks PadPick.Of before the first read of Gamepad.current (TASK-112)")]
        public void MapGamepad_AsksPadPickBeforeTheFirstReadOfThePad() {
            string body = mapGamepadBody();
            int pick = body.IndexOf("PadPick.Of(");
            int read = body.IndexOf("Gamepad.current.");
            Assert.That(pick, Is.GreaterThanOrEqualTo(0), "PadPick.Of( is not found");
            Assert.That(read, Is.GreaterThanOrEqualTo(0), "Gamepad.current. is not found");
            Assert.That(pick, Is.LessThan(read), "Gamepad.current. is read before PadPick.Of(");
        }

        [Test, Description("mapGamepad() stops before the first read of the pad when the source is VirtualOnly (TASK-112)")]
        public void MapGamepad_StopsBeforeThePadReads_WhenVirtualOnly() {
            Assert.That(Regex.IsMatch(mapGamepadBody(), @"PadSource\.VirtualOnly[\s\S]*?return;[\s\S]*?Gamepad\.current\."), Is.True,
                "mapGamepad() does not stop on VirtualOnly before the first read of the pad");
        }
    }
}
