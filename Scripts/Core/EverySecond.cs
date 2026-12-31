// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Adds up the time of the frames, and tells when a second is full.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class EverySecond {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        float _part;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Adds the time of one frame.
        /// </summary>
        /// <param name="delta">How long it was, in seconds. In a pause it is 0, so the seconds stop too.</param>
        /// <returns>How many seconds are full now. It is more than 1 only after a frame that was very long.</returns>
        public int Add(float delta) {
            if (delta <= 0f) { return 0; }
            _part += delta;
            int full = (int)_part;
            _part -= full;
            return full;
        }
    }
}
