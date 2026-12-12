// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Globalization;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Says how fast a record or a play ran against the real time. A frame is
    /// a fixed time of the game; when the PC takes longer to make it, the game
    /// goes slower than the real time.
    ///
    /// See TASK-105 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class PlaySpeedMeter {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>A frame is slow when its real time is over this many frames of game time.</summary>
        public const double SLOW = 1.5;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The game time of one frame, in seconds.</summary>
        readonly double _frame_seconds;

        /// <summary>The real time over which a frame is slow.</summary>
        readonly double _slow_seconds;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes a meter for frames of <paramref name="frame_seconds"/> of game time.</summary>
        public PlaySpeedMeter(double frame_seconds) {
            _frame_seconds = frame_seconds;
            _slow_seconds = SLOW * frame_seconds;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How many frames were taken.</summary>
        public int Frames { get; private set; }

        /// <summary>All the real time of the frames, in seconds.</summary>
        public double RealSeconds { get; private set; }

        /// <summary>How many frames were slow.</summary>
        public int SlowFrames { get; private set; }

        /// <summary>The game time over the real time: 1 is the normal speed. 0 while no real time is taken.</summary>
        public double Speed => RealSeconds > 0 ? Frames * _frame_seconds / RealSeconds : 0;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Takes the real time of one frame. It makes no bytes.</summary>
        public void Add(double real_seconds) {
            Frames++;
            RealSeconds += real_seconds;
            if (real_seconds > _slow_seconds) {
                SlowFrames++;
            }
        }

        /// <summary>The numbers as one line of the log.</summary>
        public string ToLine() {
            CultureInfo point = CultureInfo.InvariantCulture;
            return "frames=" + Frames.ToString(point) + " real_seconds=" + RealSeconds.ToString("F3", point) + " speed=" + Speed.ToString("F2", point) + " slow_frames=" + SlowFrames.ToString(point);
        }
    }
}
