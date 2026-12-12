// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// One press of a button at a time, by the given time: true on the first step, then on the
    /// first step that is the given seconds or more after the last true step. See TASK-111.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class ButtonBeat {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The seconds from one true step to the next.</summary>
        readonly double _every;

        /// <summary>The time of the last true step, or null before the first.</summary>
        double? _last;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes a beat.</summary>
        /// <param name="every">The seconds from one true step to the next.</param>
        public ButtonBeat(double every) {
            _every = every;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>True when a press is to be made at this time.</summary>
        /// <param name="time">The time now, in seconds.</param>
        public bool Step(double time) {
            if (_last is null || time - _last.Value >= _every) {
                _last = time;
                return true;
            }
            return false;
        }
    }
}
