// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Interfaces

    /// <summary>
    /// The three answers one button gives, and no more. `Human`, `Scene`,
    /// and `CameraSystem` ask a button these three things, and nothing else.
    /// The names are the same as Unity's own `ButtonControl`, so no game
    /// that reads the buttons has to change.
    ///
    /// Names from Unity (put in on 2026-12-12, by the master's word): the
    /// three names below keep Unity's own shape, not PascalCase. Every type
    /// that gives them does so only through this interface (an explicit
    /// interface member), so the names stand in this one place alone.
    ///
    /// See TASK-070 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public interface IButtonState {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Properties [noun, adjective]

        /// <summary>True while the button is held down.</summary>
        bool isPressed { get; }

        /// <summary>True on the one frame the button goes down.</summary>
        bool wasPressedThisFrame { get; }

        /// <summary>True on the one frame the button comes up.</summary>
        bool wasReleasedThisFrame { get; }
    }
}
