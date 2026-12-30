// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using UnityEngine;
using Germio.Core;

namespace Germio.Systems {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The door to sounds that are files. A game tells it each file one time, and plays it by its name. All sources are made at the start, and a
    /// play takes no new memory.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class ClipSounds : MonoBehaviour, ISoundDoor {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>
        /// How many short sounds, and how many that go on, can be there at once, and how many times one short sound can.
        /// </summary>
        const int SHOTS = 8, ROUNDS = 8, SAME = 2;

        /// <summary>
        /// The half tones of an octave, and the cents of it.
        /// </summary>
        const float TONES = 12f, CENTS = 1200f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>
        /// What plays the sounds.
        /// </summary>
        readonly AudioSource[] _sources = new AudioSource[SHOTS + ROUNDS];

        /// <summary>
        /// Which sound is in each place, and how loud it began.
        /// </summary>
        readonly (int Sound, float Volume, float Vary)[] _on = new (int Sound, float Volume, float Vary)[SHOTS + ROUNDS];

        /// <summary>
        /// The number and the place of each play.
        /// </summary>
        readonly SoundPlays _plays = new(shots: SHOTS, rounds: ROUNDS, most: SAME);

        /// <summary>
        /// The number of each name.
        /// </summary>
        readonly Dictionary<string, int> _numbers = new();

        /// <summary>
        /// All sounds.
        /// </summary>
        readonly List<ClipFact> _facts = new();

        /// <summary>
        /// The groups that are held.
        /// </summary>
        readonly HashSet<string> _held = new();

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Takes a sound. It is done one time for each, before the first play.
        /// </summary>
        /// <param name="fact">The file, and how it is played.</param>
        public void Add(ClipFact fact) {
            _numbers.Add(key: fact.Name, value: _facts.Count);
            _facts.Add(item: fact);
        }

        /// <inheritdoc/>
        public int Play(string name, float volume = 1f, float pitch = 0f, float pan = 0f) {
            int sound = _numbers.TryGetValue(key: name, value: out int number) ? number : throw new ArgumentException(message: $"no sound has the name '{name}'");
            ClipFact fact = _facts[sound];
            if (fact.Clip == null) {
                return 0;
            }
            clean();
            int play = _plays.Take(sound: sound, keep: fact.IsKept, round: fact.IsRound), place = _plays.PlaceOf(play: play);
            if (place == SoundPlaces.NONE) {
                return 0;
            }
            _on[place] = (Sound: sound, Volume: volume, Vary: fact.Vary * (UnityEngine.Random.value * 2f - 1f));
            AudioSource source = _sources[place];
            source.Stop();
            source.pitch = pitchOf(place: place, pitch: pitch);
            source.panStereo = pan;
            source.loop = fact.IsRound;
            source.clip = fact.Clip;
            if (fact.IsRound) {
                source.volume = fact.Level * volume;
                source.Play();
            } else {
                // A source is never louder than its file, and one shot of it can be.
                source.volume = 1f;
                source.PlayOneShot(clip: fact.Clip, volumeScale: fact.Level * volume);
            }
            return play;
        }

        /// <inheritdoc/>
        public void Move(int play, float volume = 1f, float pitch = 0f, float pan = 0f) {
            int place = _plays.PlaceOf(play: play);
            if (place == SoundPlaces.NONE) {
                return;
            }
            ClipFact fact = _facts[_on[place].Sound];
            AudioSource source = _sources[place];
            source.volume = fact.IsRound ? fact.Level * volume : _on[place].Volume > 0f ? volume / _on[place].Volume : 0f;
            source.pitch = pitchOf(place: place, pitch: pitch);
            source.panStereo = pan;
        }

        /// <inheritdoc/>
        public void Stop(int play) {
            int place = _plays.PlaceOf(play: play);
            if (place != SoundPlaces.NONE) {
                _sources[place].Stop();
                _plays.Free(place: place);
            }
        }

        /// <inheritdoc/>
        public void Hold(string group) {
            clean();
            _held.Add(item: group);
            for (int i = 0; i < _sources.Length; i++) {
                if (isIn(place: i, group: group)) {
                    _sources[i].Pause();
                }
            }
        }

        /// <inheritdoc/>
        public void Release(string group) {
            _held.Remove(item: group);
            for (int i = 0; i < _sources.Length; i++) {
                if (isIn(place: i, group: group)) {
                    _sources[i].UnPause();
                }
            }
        }

        /// <inheritdoc/>
        public void StopAll(string group) {
            for (int i = 0; i < _sources.Length; i++) {
                if (isIn(place: i, group: group)) {
                    _sources[i].Stop();
                    _plays.Free(place: i);
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>
        /// Makes all sources.
        /// </summary>
        void Awake() {
            for (int i = 0; i < _sources.Length; i++) {
                _sources[i] = gameObject.AddComponent<AudioSource>();
                _sources[i].playOnAwake = false;
            }
        }

        /// <summary>
        /// Gives back the places of the sounds that came to their end. A sound that is held is not at its end, though it does not play.
        /// </summary>
        void clean() {
            for (int i = 0; i < _sources.Length; i++) {
                if (_plays.IsTaken(place: i) && !_sources[i].isPlaying && !_held.Contains(item: _facts[_on[i].Sound].Group)) {
                    _plays.Free(place: i);
                }
            }
        }

        /// <summary>
        /// Gives if a sound of a group is in a place.
        /// </summary>
        bool isIn(int place, string group) {
            return _plays.IsTaken(place: place) && _facts[_on[place].Sound].Group == group;
        }

        /// <summary>
        /// Gives how fast a file goes. What was changed by chance at its beginning stays till its end.
        /// </summary>
        float pitchOf(int place, float pitch) {
            return Mathf.Pow(2f, pitch / TONES + _on[place].Vary / CENTS);
        }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// One sound that is a file, and how it is played.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class ClipFact {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>
        /// Takes what it says.
        /// </summary>
        /// <param name="name">The name of the sound.</param>
        /// <param name="clip">Its file. With none, there is no sound.</param>
        /// <param name="group">The name of its group.</param>
        /// <param name="level">How loud it is.</param>
        /// <param name="vary">How much higher or lower it is by chance each time, in cents.</param>
        /// <param name="keep">True when it does not go for another sound.</param>
        /// <param name="round">True when it goes on till it is stopped.</param>
        public ClipFact(string name, AudioClip? clip, string group, float level = 1f, float vary = 0f, bool keep = false, bool round = false) {
            Name = name;
            Clip = clip;
            Group = group;
            Level = level;
            Vary = vary;
            IsKept = keep;
            IsRound = round;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>
        /// Gets the name of the sound.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets its file, or nothing.
        /// </summary>
        public AudioClip? Clip { get; }

        /// <summary>
        /// Gets the name of its group.
        /// </summary>
        public string Group { get; }

        /// <summary>
        /// Gets how loud it is.
        /// </summary>
        public float Level { get; }

        /// <summary>
        /// Gets how much higher or lower it is by chance each time, in cents.
        /// </summary>
        public float Vary { get; }

        /// <summary>
        /// Gets a value indicating whether it does not go for another sound.
        /// </summary>
        public bool IsKept { get; }

        /// <summary>
        /// Gets a value indicating whether it goes on till it is stopped.
        /// </summary>
        public bool IsRound { get; }
    }
}
