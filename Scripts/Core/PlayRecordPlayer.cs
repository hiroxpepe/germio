// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Gives back a good record, one frame at a time, as the held value of
    /// the 19 buttons (bit n is the button at place n of `ButtonSet.NAMES`).
    /// The held value of each run is worked out once, when it is made, so a
    /// frame makes nothing new.
    ///
    /// See TASK-101 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class PlayRecordPlayer {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The held value of each run.</summary>
        readonly int[] _held;

        /// <summary>The number of frames of each run.</summary>
        readonly int[] _frames;

        /// <summary>The run now being given.</summary>
        int _run;

        /// <summary>The frames of the run now being given that are given so far.</summary>
        int _done_in_run;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes a player of a good record.</summary>
        /// <param name="record">A record with no error.</param>
        public PlayRecordPlayer(PlayRecord record) {
            int count = record.runs.Count;
            _held = new int[count];
            _frames = new int[count];
            for (int i = 0; i < count; i++) {
                int held = 0;
                foreach (string name in record.runs[i].held) {
                    held |= 1 << ButtonSet.IndexOf(name: name);
                }
                _held[i] = held;
                _frames[i] = record.runs[i].frames;
                FrameCount += _frames[i];
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The number of frames given so far.</summary>
        public int Frame { get; private set; }

        /// <summary>The number of all frames of the record.</summary>
        public int FrameCount { get; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Gives the held value of the next frame.</summary>
        /// <param name="held">The held value, or 0 after the last frame.</param>
        /// <returns>True while there is a frame; false after the last one.</returns>
        public bool Next(out int held) {
            while (_run < _frames.Length && _done_in_run >= _frames[_run]) {
                _run++;
                _done_in_run = 0;
            }
            if (_run >= _frames.Length) {
                held = 0;
                return false;
            }
            held = _held[_run];
            _done_in_run++;
            Frame++;
            return true;
        }
    }
}
