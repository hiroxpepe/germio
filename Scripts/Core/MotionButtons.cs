// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Turns the motion of each frame, one of the seven doing-states, into the
    /// buttons held, so a body moves as if a person held them.
    ///
    /// See TASK-107 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class MotionButtons {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The frames b is held after a jump starts, for a full jump.</summary>
        public const int JUMP_HOLD = 60;

        /// <summary>A turn of no more than this many degrees is not made.</summary>
        public const float TURN_NEAR = 5f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The frames b is still to be held, of the jump started last.</summary>
        int _jump_left;

        /// <summary>The buttons of the motion on the ground last given: up for a walk, up and y for a run, else none.</summary>
        int _ground_held;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        /// <summary>The bit of each button used here.</summary>
        static readonly int UP = bitOf(name: "up");

        /// <summary>The bit of y.</summary>
        static readonly int Y = bitOf(name: "y");

        /// <summary>The bit of b, the button of a jump.</summary>
        static readonly int JUMP_BUTTON = bitOf(name: "b");

        /// <summary>The bit of down.</summary>
        static readonly int DOWN = bitOf(name: "down");

        /// <summary>The bit of left.</summary>
        static readonly int LEFT = bitOf(name: "left");

        /// <summary>The bit of right.</summary>
        static readonly int RIGHT = bitOf(name: "right");

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// The held value of one frame: bit n for the button at place n of `ButtonSet.NAMES`.
        /// </summary>
        /// <param name="motion">One of the seven doing-states.</param>
        /// <param name="turn">The turn still to make, in degrees; more than 0 is to the right.</param>
        public int Next(string motion, float turn) {
            int held;
            switch (motion) {
                case "walk":
                    held = UP;
                    _ground_held = held;
                    break;
                case "run":
                    held = UP | Y;
                    _ground_held = held;
                    break;
                case "backward":
                    held = DOWN;
                    _ground_held = 0;
                    break;
                case "jump":
                    _jump_left = _jump_left > 0 ? _jump_left - 1 : JUMP_HOLD - 1;
                    return _ground_held | JUMP_BUTTON | turnOf(turn: turn);
                case "abort_jump":
                    _jump_left = 0;
                    return _ground_held | turnOf(turn: turn);
                case "idle":
                    held = 0;
                    if (_jump_left <= 0) {
                        _ground_held = 0;
                    }
                    break;
                default:
                    _jump_left = 0;
                    _ground_held = 0;
                    return turnOf(turn: turn);
            }
            if (_jump_left > 0) {
                held |= JUMP_BUTTON;
                _jump_left--;
            }
            return held | turnOf(turn: turn);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>The bit of the button of the given name.</summary>
        static int bitOf(string name) {
            return 1 << ButtonSet.IndexOf(name: name);
        }

        /// <summary>The button of a turn, or 0.</summary>
        static int turnOf(float turn) {
            if (turn > TURN_NEAR) {
                return RIGHT;
            }
            return turn < -TURN_NEAR ? LEFT : 0;
        }
    }
}
