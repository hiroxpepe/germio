// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using UnityEngine.InputSystem.Controls;
using Germio.Core;

namespace Germio {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// One button of a real device, read through `IButtonState`. It holds a
    /// Unity `ButtonControl`, and asks it at the time it is asked; it keeps
    /// nothing, so it reads the same as the control itself, at the same time.
    /// A control of a device that is not added gives false and does not throw
    /// (TASK-112), since the trace reads all 19 buttons in every frame.
    ///
    /// See TASK-100 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class ControlButtonState : IButtonState {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The control of the device that this button reads.</summary>
        ButtonControl? _control;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Properties [noun, adjective]

        // The three names come from Unity, so they are given only through
        // IButtonState. See the note on IButtonState. Until Point is called,
        // each gives false and does not throw (TASK-110). The same when the
        // device of the control is not added now (TASK-112).

        /// <summary>True while the control is held down.</summary>
        bool IButtonState.isPressed => _control is not null && _control.device.added && _control.isPressed;

        /// <summary>True on the one frame the control goes down.</summary>
        bool IButtonState.wasPressedThisFrame => _control is not null && _control.device.added && _control.wasPressedThisFrame;

        /// <summary>True on the one frame the control comes up.</summary>
        bool IButtonState.wasReleasedThisFrame => _control is not null && _control.device.added && _control.wasReleasedThisFrame;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Changes which control of the device this button reads.</summary>
        /// <param name="control">The control to read from now on.</param>
        public void Point(ButtonControl control) {
            _control = control;
        }
    }
}
