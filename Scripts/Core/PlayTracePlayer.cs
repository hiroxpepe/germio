// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using System.Globalization;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Gives back a trace of the master (TASK-110) by the place of the body, as the held value of
    /// the 19 buttons (bit n is the button at place n of `ButtonSet.NAMES`). See TASK-111.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class PlayTracePlayer {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far ahead in time, in seconds, the lines are looked at.</summary>
        const double LOOK_SECONDS = 1.0;

        /// <summary>How much further than the nearest line a line may be, and still be taken.</summary>
        const double NEAR_ROOM = 0.05;

        /// <summary>The bits of up, down, left and right.</summary>
        const int WAYS = (1 << 4) | (1 << 5) | (1 << 6) | (1 << 7);

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The time of each line.</summary>
        readonly double[] _times;

        /// <summary>The held value of each line.</summary>
        readonly int[] _held;

        /// <summary>The place of each line, x.</summary>
        readonly float[] _place_x;

        /// <summary>The place of each line, y.</summary>
        readonly float[] _place_y;

        /// <summary>The place of each line, z.</summary>
        readonly float[] _place_z;

        /// <summary>The held value of the last line that holds a way button.</summary>
        readonly int _last_way;

        /// <summary>The line now being given.</summary>
        int _at;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes a player of the text of a trace file.</summary>
        /// <param name="text">The text of a trace file.</param>
        public PlayTracePlayer(string text) {
            var times = new List<double>();
            var held = new List<int>();
            var place_x = new List<float>();
            var place_y = new List<float>();
            var place_z = new List<float>();
            foreach (string line in text.Split('\n')) {
                string[] parts = line.TrimEnd('\r').Split('\t');
                if (parts.Length < 6 || !double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double time)) {
                    continue;
                }
                if (times.Count > 0 && time == times[times.Count - 1] && time > 0) {
                    // The time is stopped (the clear): the lines from here are not taken.
                    break;
                }
                times.Add(time);
                held.Add(heldOf(names: parts[2]));
                place_x.Add(numberOf(text: parts[3]));
                place_y.Add(numberOf(text: parts[4]));
                place_z.Add(numberOf(text: parts[5]));
            }
            _times = times.ToArray();
            _held = held.ToArray();
            _place_x = place_x.ToArray();
            _place_y = place_y.ToArray();
            _place_z = place_z.ToArray();
            for (int i = _held.Length - 1; i >= 0; i--) {
                if ((_held[i] & WAYS) != 0) {
                    _last_way = _held[i];
                    break;
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The number of lines taken.</summary>
        public int Count => _times.Length;

        /// <summary>True once the last line is taken.</summary>
        public bool Done { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>The held value for the time of the level and the place of the body now.</summary>
        /// <param name="time">The time of the level now, in seconds.</param>
        /// <param name="x">The place of the body now, x.</param>
        /// <param name="y">The place of the body now, y.</param>
        /// <param name="z">The place of the body now, z.</param>
        public int Step(double time, float x, float y, float z) {
            if (_times.Length == 0) {
                Done = true;
                return 0;
            }
            if (Done) {
                return _last_way;
            }
            // The last line whose time is come.
            int by_time = _at;
            while (by_time + 1 < _times.Length && _times[by_time + 1] <= time) {
                by_time++;
            }
            // The lines looked at: from the line now, up to 1 second after it.
            int end = _at;
            while (end + 1 < _times.Length && _times[end + 1] <= _times[_at] + LOOK_SECONDS) {
                end++;
            }
            double nearest = double.MaxValue;
            for (int i = _at; i <= end; i++) {
                double far = farOf(i: i, x: x, y: y, z: z);
                if (far < nearest) {
                    nearest = far;
                }
            }
            int taken = _at;
            int best = int.MaxValue;
            for (int i = _at; i <= end; i++) {
                if (farOf(i: i, x: x, y: y, z: z) > nearest + NEAR_ROOM) {
                    continue;
                }
                int off = System.Math.Abs(i - by_time);
                if (off < best) {
                    best = off;
                    taken = i;
                }
            }
            _at = taken;
            if (_at == _times.Length - 1) {
                Done = true;
            }
            return _held[_at];
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        static float numberOf(string text) {
            return float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float number) ? number : 0f;
        }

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

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        double farOf(int i, float x, float y, float z) {
            double off_x = _place_x[i] - x;
            double off_y = _place_y[i] - y;
            double off_z = _place_z[i] - z;
            return System.Math.Sqrt((off_x * off_x) + (off_y * off_y) + (off_z * off_z));
        }
    }
}
