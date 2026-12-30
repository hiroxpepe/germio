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

        [Test, Description("A game may ask for no shake of the phone, and with nothing asked it is as before")]
        public void Vibration_IsAsked_ForEachShake() {
            Assert.That(_text, Does.Contain("public static bool UsesVibration { get; set; } = true;"));
            int shake = _text.IndexOf("AndroidVibrator.Vibrate(");
            Assert.That(shake, Is.GreaterThan(0));
            Assert.That(_text.IndexOf("AndroidVibrator.Vibrate(", shake + 1), Is.LessThan(0), "there is more than one shake");
            Assert.That(_text.Substring(0, shake), Does.Contain("_button_set is null && VirtualControllerObject && _use_vibration && UsesVibration &&"));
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

        [Test, Description("mapGamepad() asks PadPick.Of before the first read of the pad (TASK-112)")]
        public void MapGamepad_AsksPadPickBeforeTheFirstReadOfThePad() {
            string body = mapGamepadBody();
            int pick = body.IndexOf("PadPick.Of(");
            int read = body.IndexOf("pad.dpad.up");
            Assert.That(pick, Is.GreaterThanOrEqualTo(0), "PadPick.Of( is not found");
            Assert.That(read, Is.GreaterThanOrEqualTo(0), "pad.dpad.up is not found");
            Assert.That(pick, Is.LessThan(read), "the pad is read before PadPick.Of(");
        }

        [Test, Description("mapGamepad() stops before the first read of the pad when the source is VirtualOnly (TASK-112)")]
        public void MapGamepad_StopsBeforeThePadReads_WhenVirtualOnly() {
            Assert.That(Regex.IsMatch(mapGamepadBody(), @"PadSource\.VirtualOnly[\s\S]*?return;[\s\S]*?pad\.dpad\.up"), Is.True,
                "mapGamepad() does not stop on VirtualOnly before the first read of the pad");
        }

        [Test, Description("mapGamepad() reads Gamepad.current one time only, and no member of it (TASK-112)")]
        public void MapGamepad_ReadsTheDeviceOneTime() {
            string body = mapGamepadBody();
            Assert.That(Regex.Matches(body, @"Gamepad\.current").Count, Is.EqualTo(1), "Gamepad.current is not read one time only");
            Assert.That(body.Contains("Gamepad.current."), Is.False, "a member of Gamepad.current is read");
        }

        [Test, Description("mapGamepad() checks every object the pad lines go through (TASK-112)")]
        public void MapGamepad_ChecksEveryObjectTheLinesGoThrough() {
            string body = mapGamepadBody();
            Assert.That(body.Contains("pad.added"), Is.True, "pad.added is not checked");
            Assert.That(body.Contains("pad.dpad is not null"), Is.True, "pad.dpad is not checked");
            Assert.That(body.Contains("pad.rightStick is not null"), Is.True, "pad.rightStick is not checked");
        }

        [Test, Description("mapGamepad() reads the names only when PadNameWatch asks for them (TASK-113)")]
        public void MapGamepad_ReadsTheNamesOnlyWhenAsked() {
            string body = mapGamepadBody();
            Assert.That(Regex.Matches(body, @"GetJoystickNames\(").Count, Is.EqualTo(1));
            Assert.That(Regex.IsMatch(body, @"if \(_pad_names\.Asks\([^{]*\{[^}]*GetJoystickNames\("), Is.True, "the names are not read under _pad_names.Asks(");
        }

        [Test, Description("A pad that works is found, also when the last one that was used has gone (TASK-117)")]
        public void MapGamepad_LooksAtAllPads() {
            string body = mapGamepadBody();
            Assert.That(body.Contains("Gamepad.all"), Is.True, "only the last pad that was used is looked at");
            Assert.That(body.Contains("PadPick.HasName("), Is.True, "only the first name is looked at");
        }

        [Test, Description("mapGamepad() writes the facts one time in the log (TASK-112)")]
        public void MapGamepad_WritesTheFactsOneTime() {
            string body = mapGamepadBody();
            Assert.That(body.Contains("Debug.LogWarning("), Is.True, "no Debug.LogWarning(");
            Assert.That(body.Contains("_pad_missing_noted"), Is.True, "no _pad_missing_noted");
        }
    }
}
