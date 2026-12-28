// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Says which of a fixed number of places plays the next sound. A new sound takes a free place, so it does
    /// not end another one that is still there. All its memory is taken when it is made.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class SoundPlaces {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>
        /// No place, and also no sound.
        /// </summary>
        public const int NONE = -1;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>
        /// The sound in each place, or NONE when it is free.
        /// </summary>
        readonly int[] _sounds;

        /// <summary>
        /// True when the sound in the place does not go for another one.
        /// </summary>
        readonly bool[] _keeps;

        /// <summary>
        /// The turn in which each place was taken. A lower one is older.
        /// </summary>
        readonly long[] _turns;

        /// <summary>
        /// How many times one sound can be there at once.
        /// </summary>
        readonly int _most;

        /// <summary>
        /// The turn now.
        /// </summary>
        long _turn;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>
        /// Makes the places, all free.
        /// </summary>
        /// <param name="count">How many places there are.</param>
        /// <param name="most">How many times one sound can be there at once.</param>
        public SoundPlaces(int count, int most) {
            _sounds = new int[count];
            _keeps = new bool[count];
            _turns = new long[count];
            _most = most;
            for (int i = 0; i < count; i++) {
                _sounds[i] = NONE;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Takes a place for a sound. When the sound is there as many times as it can be, it takes the place of
        /// its oldest one. If not, it takes a free one, and then the oldest one that is not kept.
        /// </summary>
        /// <param name="sound">The number of the sound.</param>
        /// <param name="keep">True when it does not go for another sound.</param>
        /// <returns>The place, or NONE when all are kept.</returns>
        public int Take(int sound, bool keep) {
            int free = NONE, same = NONE, old = NONE, times = 0;
            for (int i = 0; i < _sounds.Length; i++) {
                if (_sounds[i] == NONE) {
                    free = free == NONE ? i : free;
                    continue;
                }
                if (_sounds[i] == sound) {
                    times++;
                    same = older(one: same, other: i);
                }
                if (!_keeps[i]) {
                    old = older(one: old, other: i);
                }
            }
            int place = times >= _most ? same : free != NONE ? free : old;
            if (place != NONE) {
                _sounds[place] = sound;
                _keeps[place] = keep;
                _turns[place] = ++_turn;
            }
            return place;
        }

        /// <summary>
        /// Gives a place back, since its sound is over.
        /// </summary>
        /// <param name="place">The place.</param>
        public void Free(int place) {
            _sounds[place] = NONE;
        }

        /// <summary>
        /// Finds the newest place of a sound.
        /// </summary>
        /// <param name="sound">The number of the sound.</param>
        /// <returns>The place, or NONE when the sound is not there.</returns>
        public int Find(int sound) {
            int found = NONE;
            for (int i = 0; i < _sounds.Length; i++) {
                if (_sounds[i] == sound && (found == NONE || _turns[i] > _turns[found])) {
                    found = i;
                }
            }
            return found;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>
        /// Gives the older one of two places.
        /// </summary>
        int older(int one, int other) {
            return one == NONE || _turns[other] < _turns[one] ? other : one;
        }
    }
}
