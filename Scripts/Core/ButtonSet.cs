// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The 19 buttons of `InputMapper`, worked out in code. Whoever holds the
    /// set gives it the held value once a frame, with `Tick`, before anything
    /// reads it. Every button is made once, and `Of` gives back the same one
    /// every time, so a frame makes nothing new.
    ///
    /// A button is named by a plain string in `NAMES` (the name of its field
    /// in `InputMapper`, in small letters), and found by its place there.
    ///
    /// See TASK-100 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class ButtonSet {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many buttons a set holds.</summary>
        public const int COUNT = 19;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>One button for each name, in the order of `NAMES`.</summary>
        readonly ComputedButtonState[] _buttons = makeButtons();

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Fields

        /// <summary>
        /// The names of the 19 buttons, in the order of the fields of
        /// `InputMapper`. The place of a name is its bit in the held value.
        /// </summary>
        public static readonly string[] NAMES = {
            "a", "b", "x", "y", "up", "down", "left", "right",
            "left1", "right1", "left2", "right2",
            "right_stick_up", "right_stick_down", "right_stick_left", "right_stick_right", "right_stick",
            "start", "select"
        };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How many buttons this set holds.</summary>
        public int Count => _buttons.Length;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The names of the held buttons, in the order of NAMES, with + between them (TASK-110); "" when none is held.</summary>
        public static string NamesOf(int held) {
            var names = new System.Text.StringBuilder();
            for (int i = 0; i < NAMES.Length; i++) {
                if ((held & (1 << i)) == 0) {
                    continue;
                }
                if (names.Length > 0) {
                    names.Append(value: '+');
                }
                names.Append(value: NAMES[i]);
            }
            return names.ToString();
        }

        /// <summary>Gives back the place of a name in `NAMES`, or -1 for a name that is not there.</summary>
        /// <param name="name">The name of the button.</param>
        /// <returns>The place, from 0 to 18, or -1.</returns>
        public static int IndexOf(string name) {
            return System.Array.IndexOf(array: NAMES, value: name);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Gives back the button at the given place.</summary>
        /// <param name="index">The place of the button in `NAMES`.</param>
        /// <returns>The same button every time, for one place.</returns>
        public IButtonState Of(int index) {
            return _buttons[index];
        }

        /// <summary>
        /// Takes this frame's held value: bit n is the button at place n.
        /// Bits over 18 are not read.
        /// </summary>
        /// <param name="held">The held value of all 19 buttons.</param>
        public void Tick(int held) {
            for (int i = 0; i < _buttons.Length; i++) {
                _buttons[i].Tick(held: (held & (1 << i)) != 0);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>Makes the 19 buttons, once.</summary>
        static ComputedButtonState[] makeButtons() {
            var buttons = new ComputedButtonState[COUNT];
            for (int i = 0; i < buttons.Length; i++) {
                buttons[i] = new ComputedButtonState();
            }
            return buttons;
        }
    }
}
