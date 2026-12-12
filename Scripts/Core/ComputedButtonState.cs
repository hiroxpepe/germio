// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// A button worked out from one plain signal, "is it held down now",
    /// given once a frame. No Unity type stands behind it. It reads one
    /// held value a frame, so a press and a release never both read true
    /// on the same frame.
    ///
    /// See TASK-070 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class ComputedButtonState : IButtonState {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The held value of the last Tick.</summary>
        bool _held;

        /// <summary>True when the last Tick took the button down.</summary>
        bool _went_down;

        /// <summary>True when the last Tick took the button up.</summary>
        bool _went_up;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Properties [noun, adjective]

        // The three names come from Unity, so they are given only through
        // IButtonState. See the note on IButtonState.

        /// <summary>True while the button is held down.</summary>
        bool IButtonState.isPressed => _held;

        /// <summary>True on the one frame the button goes down.</summary>
        bool IButtonState.wasPressedThisFrame => _went_down;

        /// <summary>True on the one frame the button comes up.</summary>
        bool IButtonState.wasReleasedThisFrame => _went_up;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Takes this frame's held value. Call it once, and only once, a
        /// frame, before anything reads the three answers.
        /// </summary>
        /// <param name="held">True if the button is held down this frame.</param>
        public void Tick(bool held) {
            _went_down = held && !_held;
            _went_up = !held && _held;
            _held = held;
        }
    }
}
