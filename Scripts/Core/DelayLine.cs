// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Things that are to be done after a fixed time, one after the other (germio TASK-113). It takes the
    /// place of a timer of `UniRx`, which makes memory each time. All its places are made once.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class DelayLine {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The time from the start of a thing to its end.</summary>
        readonly float _seconds;

        /// <summary>The times at which the things end, from the first on.</summary>
        readonly float[] _ends;

        /// <summary>The place of the first thing, and how many there are.</summary>
        int _first, _held;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes a line.</summary>
        /// <param name="seconds">The time from the start of a thing to its end.</param>
        /// <param name="size">The most things that wait at one time. One more is left out.</param>
        public DelayLine(float seconds, int size) {
            _seconds = seconds;
            _ends = new float[size];
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Puts in one thing.</summary>
        /// <param name="now">The time of the game.</param>
        public void Begin(float now) {
            if (_held == _ends.Length) {
                return;
            }
            _ends[(_first + _held) % _ends.Length] = now + _seconds;
            _held++;
        }

        /// <summary>Takes out one thing whose time has come. It gives false when there is none.</summary>
        /// <param name="now">The time of the game.</param>
        public bool TryEnd(float now) {
            if (_held == 0 || now < _ends[_first]) {
                return false;
            }
            _first = (_first + 1) % _ends.Length;
            _held--;
            return true;
        }
    }
}
