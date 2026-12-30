// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Gives each play of a sound its number and its place. A number is used one time only, so the number of a play that is over is never that of
    /// another one. Short sounds and sounds that go on have places of their own. All its memory is taken when it is made.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class SoundPlays {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>
        /// The places of the short sounds, and those of the sounds that go on.
        /// </summary>
        readonly SoundPlaces _shots, _rounds;

        /// <summary>
        /// The number of the play in each place, or 0 when it is over.
        /// </summary>
        readonly int[] _plays;

        /// <summary>
        /// How many places the short sounds have.
        /// </summary>
        readonly int _first;

        /// <summary>
        /// The last number that was given.
        /// </summary>
        int _last;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>
        /// Makes the places.
        /// </summary>
        /// <param name="shots">How many short sounds can be there at once.</param>
        /// <param name="rounds">How many sounds that go on can be there at once.</param>
        /// <param name="most">How many times one short sound can be there at once.</param>
        public SoundPlays(int shots, int rounds, int most) {
            _shots = new SoundPlaces(count: shots, most: most);
            _rounds = new SoundPlaces(count: rounds, most: 1);
            _plays = new int[shots + rounds];
            _first = shots;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Gives a new play its number, or 0 when there is no place for it.
        /// </summary>
        /// <param name="sound">The number of the sound.</param>
        /// <param name="keep">True when it does not go for another sound.</param>
        /// <param name="round">True when it goes on till it is stopped.</param>
        public int Take(int sound, bool keep, bool round) {
            int place = round ? _rounds.Take(sound: sound, keep: keep) : _shots.Take(sound: sound, keep: keep);
            if (place == SoundPlaces.NONE) {
                return 0;
            }
            _last = _last == int.MaxValue ? 1 : _last + 1;
            _plays[round ? _first + place : place] = _last;
            return _last;
        }

        /// <summary>
        /// Gives the place of a play. The sounds that go on come after the short ones. With a play that is over, there is none.
        /// </summary>
        /// <param name="play">The number of the play.</param>
        public int PlaceOf(int play) {
            return play == 0 ? SoundPlaces.NONE : Array.IndexOf(array: _plays, value: play);
        }

        /// <summary>
        /// Says that the play in a place is over.
        /// </summary>
        /// <param name="place">The place.</param>
        public void Free(int place) {
            _plays[place] = 0;
            if (place < _first) {
                _shots.Free(place: place);
            } else {
                _rounds.Free(place: place - _first);
            }
        }

        /// <summary>
        /// Gives if a play is in a place.
        /// </summary>
        /// <param name="place">The place.</param>
        public bool IsTaken(int place) {
            return _plays[place] != 0;
        }
    }
}
