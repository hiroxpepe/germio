// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Holds the signals that rules have asked for, till their time has come. The first to come is the one with the least time left, and of two with the same time the one that was asked for first.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class SignalClock {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>
        /// For how many there is room with no new memory.
        /// </summary>
        const int ROOM = 32;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly List<string> _ids = new List<string>(capacity: ROOM);
        readonly List<float> _left = new List<float>(capacity: ROOM);

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Puts a signal in.
        /// </summary>
        /// <param name="id">Its name.</param>
        /// <param name="after">In how many seconds it comes.</param>
        public void Add(string id, float after) {
            _ids.Add(item: id);
            _left.Add(item: after > 0f ? after : 0f);
        }

        /// <summary>
        /// Lets time go by.
        /// </summary>
        /// <param name="seconds">How much. In a pause it is 0.</param>
        public void Step(float seconds) {
            for (int i = 0; i < _left.Count; i++) { _left[i] -= seconds; }
        }

        /// <summary>
        /// Takes out the next signal whose time has come.
        /// </summary>
        /// <param name="id">Its name, or no text.</param>
        /// <returns>False when there is none.</returns>
        public bool Take(out string id) {
            int at = -1;
            for (int i = 0; i < _left.Count; i++) {
                if (_left[i] <= 0f && (at < 0 || _left[i] < _left[at])) { at = i; }
            }
            id = at < 0 ? string.Empty : _ids[at];
            if (at < 0) { return false; }
            _ids.RemoveAt(index: at);
            _left.RemoveAt(index: at);
            return true;
        }

        /// <summary>
        /// Forgets all of them.
        /// </summary>
        public void Clear() {
            _ids.Clear();
            _left.Clear();
        }
    }
}
