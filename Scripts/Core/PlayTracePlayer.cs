// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using System.Globalization;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Gives back a trace of the master (TASK-110), by the time of the level, as the held value of
    /// the 19 buttons (bit n is the button at place n of `ButtonSet.NAMES`). See TASK-111.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class PlayTracePlayer {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The time of each line.</summary>
        readonly double[] _times;

        /// <summary>The held value of each line.</summary>
        readonly int[] _held;

        /// <summary>The line now being given.</summary>
        int _at;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes a player of the text of a trace file.</summary>
        /// <param name="text">The text of a trace file.</param>
        public PlayTracePlayer(string text) {
            var times = new List<double>();
            var held = new List<int>();
            foreach (string line in text.Split('\n')) {
                string[] parts = line.TrimEnd('\r').Split('\t');
                if (parts.Length < 3 || !double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double time)) {
                    continue;
                }
                times.Add(time);
                held.Add(heldOf(names: parts[2]));
            }
            _times = times.ToArray();
            _held = held.ToArray();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The number of lines.</summary>
        public int Count => _times.Length;

        /// <summary>True once the trace is at its end: the last line, or a stopped time.</summary>
        public bool Done { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>The held value for the time of the level now.</summary>
        /// <param name="time">The time of the level now, in seconds.</param>
        public int Step(double time) {
            if (Done || _times.Length == 0) {
                Done = true;
                return 0;
            }
            while (_at + 1 < _times.Length && _times[_at + 1] <= time) {
                if (_times[_at + 1] == _times[_at] && _times[_at] > 0) {
                    // The time of the level is stopped (the clear): the trace ends here.
                    Done = true;
                    break;
                }
                _at++;
            }
            if (_at == _times.Length - 1) {
                Done = true;
            }
            return _held[_at];
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        static int heldOf(string names) {
            int held = 0;
            foreach (string name in names.Split('+')) {
                int index = ButtonSet.IndexOf(name: name);
                if (index >= 0) {
                    held |= 1 << index;
                }
            }
            return held;
        }
    }
}
