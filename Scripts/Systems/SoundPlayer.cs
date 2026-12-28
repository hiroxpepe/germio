// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using UnityEngine;
using Germio.Core;

namespace Germio.Systems {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Plays sounds beside one another. A short sound has a source of its own, so a new one does not end it.
    /// A sound that goes on has a place, and is stopped by the number of that place. All sources are made at
    /// the start, and a play takes no new memory.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class SoundPlayer : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>
        /// How many short sounds, and how many that go on, can be there at once.
        /// </summary>
        const int SHOTS = 8, LOOPS = 8;

        /// <summary>
        /// How many times one short sound can be there at once.
        /// </summary>
        const int SAME = 2;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>
        /// The places of the sounds that go on: what the feet and hands of the cat do, and the water.
        /// </summary>
        public const int FEET = 0, WATER = 1;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>
        /// What plays the short sounds.
        /// </summary>
        readonly AudioSource[] _shots = new AudioSource[SHOTS];

        /// <summary>
        /// What plays the sounds that go on.
        /// </summary>
        readonly AudioSource[] _loops = new AudioSource[LOOPS];

        /// <summary>
        /// Says which source plays the next short sound.
        /// </summary>
        readonly SoundPlaces _places = new SoundPlaces(count: SHOTS, most: SAME);

        /// <summary>
        /// True in a pause, and true when no sound goes on any more in this scene.
        /// </summary>
        bool _paused, _ended;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Plays a short sound.
        /// </summary>
        /// <param name="sound">The number of the sound, by which the same one is known again.</param>
        /// <param name="clip">Its file. With none, there is no sound.</param>
        /// <param name="volume">How loud it is. It can be more than one.</param>
        /// <param name="pitch">How high it is. One is as in the file.</param>
        /// <param name="keep">True when it does not go for another sound.</param>
        public void Play(int sound, AudioClip? clip, float volume = 1f, float pitch = 1f, bool keep = false) {
            if (clip == null) {
                return;
            }
            for (int i = 0; i < SHOTS; i++) {
                if (!_shots[i].isPlaying) {
                    _places.Free(place: i);
                }
            }
            int place = _places.Take(sound: sound, keep: keep);
            if (place == SoundPlaces.NONE) {
                return;
            }
            AudioSource shot = _shots[place];
            shot.Stop();
            shot.pitch = pitch;
            shot.PlayOneShot(clip: clip, volumeScale: volume);
        }

        /// <summary>
        /// Keeps a sound going. It is called in each frame, and the sound ends by itself when it is not.
        /// </summary>
        /// <param name="place">The place of the sound.</param>
        /// <param name="clip">Its file. With none, there is no sound.</param>
        /// <param name="volume">How loud it is now.</param>
        /// <param name="pitch">How high it is now. One is as in the file.</param>
        /// <param name="round">True when the end of the file goes into its beginning. Then it goes on till it is stopped.</param>
        public void Keep(int place, AudioClip? clip, float volume = 1f, float pitch = 1f, bool round = false) {
            AudioSource loop = _loops[place];
            if (_paused || _ended) {
                return;
            }
            loop.volume = volume;
            loop.pitch = pitch;
            loop.loop = round;
            if (loop.isPlaying && loop.clip == clip) {
                return;
            }
            loop.Stop();
            if (clip == null) {
                return;
            }
            loop.clip = clip;
            loop.Play();
        }

        /// <summary>
        /// Stops the sound that goes on in a place.
        /// </summary>
        /// <param name="place">The place.</param>
        public void Stop(int place) {
            _loops[place].Stop();
        }

        /// <summary>
        /// Stops all sounds that go on, and lets none begin again in this scene.
        /// </summary>
        public void EndLoops() {
            _ended = true;
            for (int i = 0; i < LOOPS; i++) {
                _loops[i].Stop();
            }
        }

        /// <summary>
        /// Holds the sounds that go on.
        /// </summary>
        public void Pause() {
            _paused = true;
            for (int i = 0; i < LOOPS; i++) {
                _loops[i].Pause();
            }
        }

        /// <summary>
        /// Lets the sounds that were held go on.
        /// </summary>
        public void GoOn() {
            _paused = false;
            for (int i = 0; i < LOOPS; i++) {
                _loops[i].UnPause();
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>
        /// Makes all sources.
        /// </summary>
        void Awake() {
            for (int i = 0; i < SHOTS; i++) {
                _shots[i] = make();
            }
            for (int i = 0; i < LOOPS; i++) {
                _loops[i] = make();
            }
        }

        /// <summary>
        /// Makes one source.
        /// </summary>
        AudioSource make() {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            return source;
        }
    }
}
