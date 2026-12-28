// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// How fast a body turns, from the moment that a button goes down till some time after it is up.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class TurnStep {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Goes on by one frame. To the other side it comes to rest first.
        /// </summary>
        /// <param name="now">How fast it turns now, in degrees in a second. More than 0 is to the right.</param>
        /// <param name="to">How fast it is to turn.</param>
        /// <param name="top">The most that it turns.</param>
        /// <param name="start">How long it takes from rest to the most, in seconds. 0 is at once.</param>
        /// <param name="end">How long it takes from the most to rest, in seconds. 0 is at once.</param>
        /// <param name="seconds">The time of the frame.</param>
        public static float Go(float now, float to, float top, float start, float end, float seconds) {
            if (to == 0f || now * to < 0f) {
                float rest = near(now: now, to: 0f, top: top, time: end, seconds: seconds);
                return to == 0f || rest != 0f ? rest : near(now: 0f, to: to, top: top, time: start, seconds: end > 0f ? 0f : seconds);
            }
            return near(now: now, to: to, top: top, time: start, seconds: seconds);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>
        /// Goes nearer to a value, and not over it.
        /// </summary>
        static float near(float now, float to, float top, float time, float seconds) {
            if (time <= 0f) {
                return to;
            }
            float step = top / time * seconds;
            return Math.Abs(to - now) <= step ? to : now + Math.Sign(to - now) * step;
        }
    }
}
