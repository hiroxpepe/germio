// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Says if a body is on the ground, from its touches and the time without them (germio TASK-115).
    /// It is made once for a body, and makes nothing after that.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class FootState {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>A sum of normals shorter than this has no way.</summary>
        const float SUM_LEAST = 0.01f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The least up part of a normal that is from under (45 degrees).</summary>
        public const float UP_LEAST = 0.707f;

        /// <summary>The most speed up, in a second, at which a touch is taken.</summary>
        public const float RISE_MOST = 2.0f;

        /// <summary>The seconds with no touch for which the body is on the ground still.</summary>
        public const float KEEP_SECONDS = 0.1f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The normals of the touches of this step, put together.</summary>
        float _sum_x, _sum_y, _sum_z;

        /// <summary>The seconds with no touch taken.</summary>
        float _away;

        /// <summary>True when a touch was taken in this step.</summary>
        bool _touched;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>True when the body is on the ground.</summary>
        public bool Grounded { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Takes one touch of this step. It gives true only for a landing.</summary>
        /// <param name="x">The x of the normal, from the piece to the body.</param>
        /// <param name="y">The y of the normal.</param>
        /// <param name="z">The z of the normal.</param>
        /// <param name="rise">The speed up of the body.</param>
        /// <param name="climbing">True while the body climbs.</param>
        public bool Touch(float x, float y, float z, float rise, bool climbing) {
            if (rise > RISE_MOST || (climbing && !Grounded)) {
                return false;
            }
            _sum_x += x;
            _sum_y += y;
            _sum_z += z;
            if (y < UP_LEAST && !isHeld()) {
                return false;
            }
            _touched = true;
            if (Grounded) {
                return false;
            }
            Grounded = true;
            return true;
        }

        /// <summary>Ends the step before. Called at the start of each step of the physics.</summary>
        /// <param name="seconds">The seconds of one step.</param>
        /// <param name="sleeping">True when the body sleeps, so no touch is told.</param>
        public void Step(float seconds, bool sleeping) {
            if (_touched) {
                _away = 0f;
            } else if (!sleeping) {
                _away += seconds;
                if (_away > KEEP_SECONDS) {
                    Grounded = false;
                }
            }
            _touched = false;
            _sum_x = _sum_y = _sum_z = 0f;
        }

        /// <summary>The jump button is taken: the body is in the air at once.</summary>
        public void Leap() {
            Grounded = false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>True when the touches of this step, put together, hold the body from under.</summary>
        bool isHeld() {
            float size = (float) Math.Sqrt(_sum_x * _sum_x + _sum_y * _sum_y + _sum_z * _sum_z);
            return size >= SUM_LEAST && _sum_y >= UP_LEAST * size;
        }
    }
}
