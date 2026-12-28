// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using UnityEngine;
using Germio;

namespace Germio.Systems {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Manages sound effects and background music.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class SoundSystem : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // References [bool => is+adjective, has+past participle, can+verb prototype, triad verb]

        /// <summary>
        /// Gets the sound effect clip for item interaction.
        /// </summary>
        [SerializeField] AudioClip _se_item_clip;

        /// <summary>
        /// Gets the sound effect clip for jumping.
        /// </summary>
        [SerializeField] AudioClip _se_jump_clip;

        /// <summary>
        /// Gets the sound effect clip for climbing.
        /// </summary>
        [SerializeField] AudioClip _se_climb_clip;

        /// <summary>
        /// Gets the sound effect clip for walking.
        /// </summary>
        [SerializeField] AudioClip _se_walk_clip;

        /// <summary>
        /// Gets the sound effect clip for running.
        /// </summary>
        [SerializeField] AudioClip _se_run_clip;

        /// <summary>
        /// Gets the sound effect clip for grounding.
        /// </summary>
        [SerializeField] AudioClip _se_grounded_clip;

        /// <summary>
        /// Gets the background music clip for level beat.
        /// </summary>
        [SerializeField] AudioClip _bgm_beat_level_clip;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>
        /// Gets what plays the sound effects.
        /// </summary>
        SoundPlayer _player;

        /// <summary>
        /// Gets the audio source for background music.
        /// </summary>
        AudioSource _audio_source_bgm;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>
        /// Gets what plays the sound effects, for the sounds that a game has beside these.
        /// </summary>
        public SoundPlayer Player { get => _player; }

        /// <summary>
        /// Gets or sets what a game does in place of the sounds that are played here. With none, they are played.
        /// </summary>
        public Action<SfxClip>? Instead { get; set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Plays the specified sound effect clip.
        /// </summary>
        /// <param name="type">Type of sound effect to play.</param>
        public void Play(SfxClip type) {
            if (Instead != null) {
                Instead(type);
                return;
            }
            switch (type) {
                case SfxClip.Item:
                    _player.Play(sound: (int) type, clip: _se_item_clip, volume: 2.5f, keep: true);
                    break;
                case SfxClip.Jump:
                    _player.Stop(place: SoundPlayer.FEET);
                    _player.Play(sound: (int) type, clip: _se_jump_clip);
                    break;
                case SfxClip.Climb:
                    _player.Keep(place: SoundPlayer.FEET, clip: _se_climb_clip);
                    break;
                case SfxClip.Walk:
                    _player.Keep(place: SoundPlayer.FEET, clip: _se_walk_clip);
                    break;
                case SfxClip.Run:
                    _player.Keep(place: SoundPlayer.FEET, clip: _se_run_clip);
                    break;
                case SfxClip.Grounded:
                    _player.Stop(place: SoundPlayer.FEET);
                    _player.Play(sound: (int) type, clip: _se_grounded_clip, volume: 0.65f);
                    break;
            }
        }

        /// <summary>
        /// Plays the specified background music clip.
        /// </summary>
        /// <param name="type">Type of background music to play.</param>
        public void Play(MusicClip type) {
            switch (type) {
                case MusicClip.BeatLevel:
                    _player.EndLoops();
                    _audio_source_bgm.Stop();
                    _audio_source_bgm.clip = _bgm_beat_level_clip;
                    _audio_source_bgm.Play();
                    break;
            }
        }

        /// <summary>
        /// Stops the sound of the feet and hands. A short sound goes on to its end.
        /// </summary>
        public void StopSfxClip() {
            if (Instead == null) {
                _player.Stop(place: SoundPlayer.FEET);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>
        /// Tells one time that a sound has no file.
        /// </summary>
        static void tellMissing(string name, AudioClip clip) {
            if (clip == null) {
                GermioLog.Write(message: $"[Germio SoundSystem] no file for {name}, so it has no sound");
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // Awake is called when the script instance is being loaded.
        void Awake() {
            _audio_source_bgm = GetComponents<AudioSource>()[1]; // BGM
            _player = gameObject.AddComponent<SoundPlayer>();
        }

        // Start is called before the first frame update.
        void Start() {
            tellMissing(name: nameof(_se_item_clip), clip: _se_item_clip);
            tellMissing(name: nameof(_se_jump_clip), clip: _se_jump_clip);
            tellMissing(name: nameof(_se_climb_clip), clip: _se_climb_clip);
            tellMissing(name: nameof(_se_walk_clip), clip: _se_walk_clip);
            tellMissing(name: nameof(_se_run_clip), clip: _se_run_clip);
            tellMissing(name: nameof(_se_grounded_clip), clip: _se_grounded_clip);
            GameObject game = GameObject.Find(name: Env.GAME_SYSTEM);
            if (game != null && game.TryGetComponent(component: out GameSystem system)) {
                system.Paused += _player.Pause;
                system.Resumed += _player.GoOn;
            }
        }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Enums [noun]

    /// <summary>
    /// Specifies the types of sound effects.
    /// </summary>
    public enum SfxClip {
        /// <summary>
        /// Represents the sound effect for item interaction.
        /// </summary>
        Item,

        /// <summary>
        /// Represents the sound effect for jumping.
        /// </summary>
        Jump,

        /// <summary>
        /// Represents the sound effect for climbing.
        /// </summary>
        Climb,

        /// <summary>
        /// Represents the sound effect for walking.
        /// </summary>
        Walk,

        /// <summary>
        /// Represents the sound effect for running.
        /// </summary>
        Run,

        /// <summary>
        /// Represents the sound effect for grounding.
        /// </summary>
        Grounded,

        /// <summary>
        /// Represents the sound effect for pushing.
        /// </summary>
        Push
    }

    /// <summary>
    /// Specifies the types of background music.
    /// </summary>
    public enum MusicClip {
        /// <summary>
        /// Represents the background music for level beat.
        /// </summary>
        BeatLevel
    }
}