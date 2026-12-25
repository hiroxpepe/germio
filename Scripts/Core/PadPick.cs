// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Enums [noun]

    /// <summary>Where `InputMapper.mapGamepad()` reads the buttons from (germio TASK-112).</summary>
    public enum PadSource {
        /// <summary>The keys; the virtual controller is off.</summary>
        Keys,
        /// <summary>The virtual controller is on, and no pad is read.</summary>
        VirtualOnly,
        /// <summary>The virtual controller is on, and the pad is read.</summary>
        VirtualAndPad,
        /// <summary>The pad is read; the virtual controller is off.</summary>
        PadOnly,
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The choice of what `InputMapper.mapGamepad()` reads (germio TASK-112): pure, and it makes nothing.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class PadPick {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Gives the source for the three facts of the frame.</summary>
        /// <param name="pad_named">True when the first name of the old input list is not empty.</param>
        /// <param name="pad_present">True when the new input system has a gamepad device.</param>
        /// <param name="on_windows">True on a Windows player or the Windows editor.</param>
        public static PadSource Of(bool pad_named, bool pad_present, bool on_windows) {
            // On Windows the name says nothing: a pad that went off leaves an empty one (TASK-117).
            if (pad_present && (pad_named || on_windows)) {
                return PadSource.PadOnly;
            }
            if (on_windows) {
                return PadSource.Keys;
            }
            return pad_present ? PadSource.VirtualAndPad : PadSource.VirtualOnly;
        }

        /// <summary>Says if one of the names is there.</summary>
        /// <param name="names">What `Input.GetJoystickNames()` gave.</param>
        public static bool HasName(string[] names) {
            for (int i = 0; i < names.Length; i++) {
                if (names[i] != "") {
                    return true;
                }
            }
            return false;
        }
    }
}
