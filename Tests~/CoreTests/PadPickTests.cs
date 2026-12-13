// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Germio.Core;
using NUnit.Framework;

namespace Germio.Tests.Core {
    /// <summary>
    /// The choice of what `InputMapper.mapGamepad()` reads (germio TASK-112, decision table rows 1 to 8).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class PadPickTests {
#nullable enable

        [Test, Description("Row 1: no name, no pad, not Windows: the virtual controller only")]
        public void Of_NoName_NoPad_NotWindows_IsVirtualOnly() {
            Assert.That(PadPick.Of(pad_named: false, pad_present: false, on_windows: false), Is.EqualTo(PadSource.VirtualOnly));
        }

        [Test, Description("Row 2: no name, no pad, Windows: the keys")]
        public void Of_NoName_NoPad_Windows_IsKeys() {
            Assert.That(PadPick.Of(pad_named: false, pad_present: false, on_windows: true), Is.EqualTo(PadSource.Keys));
        }

        [Test, Description("Row 3: no name, a pad, not Windows: the virtual controller and the pad")]
        public void Of_NoName_Pad_NotWindows_IsVirtualAndPad() {
            Assert.That(PadPick.Of(pad_named: false, pad_present: true, on_windows: false), Is.EqualTo(PadSource.VirtualAndPad));
        }

        [Test, Description("Row 4: no name, a pad, Windows: the keys")]
        public void Of_NoName_Pad_Windows_IsKeys() {
            Assert.That(PadPick.Of(pad_named: false, pad_present: true, on_windows: true), Is.EqualTo(PadSource.Keys));
        }

        [Test, Description("Row 5: a name, no pad, not Windows: the virtual controller only")]
        public void Of_Name_NoPad_NotWindows_IsVirtualOnly() {
            Assert.That(PadPick.Of(pad_named: true, pad_present: false, on_windows: false), Is.EqualTo(PadSource.VirtualOnly));
        }

        [Test, Description("Row 6: a name, no pad, Windows: the keys (the error of the PC)")]
        public void Of_Name_NoPad_Windows_IsKeys() {
            Assert.That(PadPick.Of(pad_named: true, pad_present: false, on_windows: true), Is.EqualTo(PadSource.Keys));
        }

        [Test, Description("Row 7: a name, a pad, not Windows: the pad")]
        public void Of_Name_Pad_NotWindows_IsPadOnly() {
            Assert.That(PadPick.Of(pad_named: true, pad_present: true, on_windows: false), Is.EqualTo(PadSource.PadOnly));
        }

        [Test, Description("Row 8: a name, a pad, Windows: the pad")]
        public void Of_Name_Pad_Windows_IsPadOnly() {
            Assert.That(PadPick.Of(pad_named: true, pad_present: true, on_windows: true), Is.EqualTo(PadSource.PadOnly));
        }
    }
}
