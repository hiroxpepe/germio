// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The fingers that were on the glass of a phone before a scene began. For Unity such a finger is a new
    /// touch in the new scene, so one long press of a button was a press in each scene that came after it.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class OldFingers {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>
        /// The buttons that go on under an old finger: the cross to walk, and the one to run.
        /// </summary>
        const string WAY = "/dpad/", RUN = "/buttonNorth";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>
        /// The numbers of the fingers.
        /// </summary>
        readonly List<int> _ids = new();

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>
        /// True while one of them is still there.
        /// </summary>
        public bool Any { get => _ids.Count > 0; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// True when a button has to wait till an old finger is gone.
        /// </summary>
        /// <param name="control_path">The control that the button is for.</param>
        public static bool Waits(string control_path) {
            return !control_path.Contains(WAY) && !control_path.EndsWith(RUN, StringComparison.Ordinal);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Takes in a finger that is there when the scene begins.
        /// </summary>
        /// <param name="id">The number of the finger.</param>
        public void Add(int id) {
            _ids.Add(item: id);
        }

        /// <summary>
        /// True when a finger was there before the scene began, and has not gone since.
        /// </summary>
        /// <param name="id">The number of the finger.</param>
        public bool IsOld(int id) {
            return _ids.Contains(item: id);
        }

        /// <summary>
        /// Takes out the fingers that have gone. A number is given again to the next finger, so this is done in each frame.
        /// </summary>
        /// <param name="is_there">Tells if a finger is still there, and was not put down in this frame.</param>
        public void Step(Func<int, bool> is_there) {
            for (int i = _ids.Count - 1; i >= 0; i--) {
                if (!is_there(arg: _ids[i])) {
                    _ids.RemoveAt(index: i);
                }
            }
        }
    }
}
