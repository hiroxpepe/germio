// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.IO;
using NUnit.Framework;

using Germio.Core;

namespace Germio.Tests.Core {
    /// <summary>
    /// A finger that was on the glass before a scene began does not press a button of that scene (germio TASK-119).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class OldFingersTests {
#nullable enable

        static readonly string MAPPER = Path.GetFullPath(
            Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../Scripts/InputMapper.cs"));

        [TestCase("<Gamepad>/select", true)]
        [TestCase("<Gamepad>/start", true)]
        [TestCase("<Gamepad>/buttonSouth", true)]
        [TestCase("<Gamepad>/buttonEast", true)]
        [TestCase("<Gamepad>/buttonWest", true)]
        [TestCase("<Gamepad>/leftTrigger", true)]
        [TestCase("<Gamepad>/rightShoulder", true)]
        [TestCase("<Gamepad>/buttonNorth", false)]
        [TestCase("<Gamepad>/dpad/up", false)]
        [TestCase("<Gamepad>/dpad/left", false)]
        [Description("To walk and to run goes on when a level begins again under the finger. All others wait")]
        public void Waits_AllButTheWayAndTheRun(string path, bool expected) {
            Assert.That(OldFingers.Waits(control_path: path), Is.EqualTo(expected));
        }

        [Test, Description("The finger that was there is old till it goes, and another one is not")]
        public void IsOld_TillTheFingerIsGone() {
            var fingers = new OldFingers();
            fingers.Add(id: 0);
            Assert.That((fingers.IsOld(id: 0), fingers.IsOld(id: 1), fingers.Any), Is.EqualTo((true, false, true)));
            fingers.Step(is_there: id => true);
            Assert.That(fingers.IsOld(id: 0), Is.True);
            fingers.Step(is_there: id => false);
            Assert.That((fingers.IsOld(id: 0), fingers.Any), Is.EqualTo((false, false)));
        }

        [Test, Description("One of two goes, and the other one stays old")]
        public void Step_TakesOutOnlyTheOneThatIsGone() {
            var fingers = new OldFingers();
            fingers.Add(id: 0);
            fingers.Add(id: 1);
            fingers.Step(is_there: id => id == 1);
            Assert.That((fingers.IsOld(id: 0), fingers.IsOld(id: 1)), Is.EqualTo((false, true)));
        }

        [Test, Description("Each scene with buttons of a phone has it, with nothing to do for a game")]
        public void InputMapper_PutsItOnTheButtons() {
            Assert.That(File.ReadAllText(path: MAPPER), Does.Contain("ButtonWait.PutOn("));
        }
    }
}
