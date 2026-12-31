// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using static UnityEngine.GameObject;
using static UnityEngine.SceneManagement.SceneManager;
using UniRx;
using UniRx.Triggers;
using Germio;
using Germio.Core;
using static Germio.Env;
using static Germio.Utils;

namespace Germio.Systems {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Manages game status notifications.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class NoticeSystem : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>
        /// The notify that has a text, when the scene gives no other.
        /// </summary>
        const string CLEAR_NOTICE = "level_clear";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>
        /// Gets the frame count for FPS calculation.
        /// </summary>
        int _frame_count;

        /// <summary>
        /// Gets the elapsed time for FPS calculation.
        /// </summary>
        float _elapsed_time;

        /// <summary>
        /// Gets the mode that is on the screen now.
        /// </summary>
        string? _mode_shown;

        /// <summary>
        /// Gets whether the mode was put on the screen at least one time.
        /// </summary>
        bool _mode_told;

        /// <summary>
        /// Gets the notifies that have a text. A game may give its own.
        /// </summary>
        [SerializeField] string[] _notice_ids = { CLEAR_NOTICE };

        /// <summary>
        /// Gets the text for each of the notifies, in the same order.
        /// </summary>
        [SerializeField] string[] _notice_texts = { MESSAGE_LEVEL_CLEAR };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // protected Fields

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // References [bool => is+adjective, has+past participle, can+verb prototype, triad verb]

        /// <summary>
        /// Gets the text field for displaying messages.
        /// </summary>
        [FormerlySerializedAs("_message_text")]
        [SerializeField] protected Text MessageText;

        /// <summary>
        /// Gets the text field for displaying target information.
        /// </summary>
        [FormerlySerializedAs("_targets_text")]
        [SerializeField] protected Text TargetsText;

        /// <summary>
        /// Gets the text field for displaying points.
        /// </summary>
        [FormerlySerializedAs("_points_text")]
        [SerializeField] protected Text PointsText;

        /// <summary>
        /// Gets the text field for displaying the game mode.
        /// </summary>
        [FormerlySerializedAs("_mode_text")]
        [SerializeField] protected Text ModeText;

        /// <summary>
        /// Gets the text field for displaying energy information (used for development).
        /// </summary>
        [FormerlySerializedAs("_energy_text")]
        [SerializeField] protected Text EnergyText;

        /// <summary>
        /// Gets the text field for displaying power information (used for development).
        /// </summary>
        [FormerlySerializedAs("_power_text")]
        [SerializeField] protected Text PowerText;

        /// <summary>
        /// Gets the text field for displaying FPS information (used for development).
        /// </summary>
        [FormerlySerializedAs("_fps_text")]
        [SerializeField] protected Text FpsText;

        /// <summary>
        /// Gets the reference to the game system.
        /// </summary>
        protected GameSystem GameSystem;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // protected Methods [verb]

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // update Methods handler.

        /// <summary>
        /// Handles the loading of ability-related methods during Awake.
        /// </summary>
        protected virtual void abilities_OnAwake() { }

        /// <summary>
        /// Handles the updating of ability-related methods during Start.
        /// </summary>
        protected virtual void abilities_OnStart() { }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // update Methods

        // Awake is called when the script instance is being loaded.
        void Awake() {
            GameSystem = Find(name: GAME_SYSTEM).Get<GameSystem>();

            /// <summary>
            /// Handles the event when the game has been paused.
            /// </summary>
            GameSystem.Paused += () => {
                GermioLog.Write(message: "[Germio NoticeSystem] Paused fired");
                if (!GameSystem.HasEnded) { MessageText.text = MESSAGE_GAME_PAUSE; }
            };

            /// <summary>
            /// Handles the event when the game has been resumed.
            /// </summary>
            GameSystem.Resumed += () => {
                GermioLog.Write(message: "[Germio NoticeSystem] Resumed fired");
                MessageText.text = string.Empty;
            };

            /// <summary>
            /// Handles the event when a new level has started.
            /// </summary>
            GameSystem.LevelStarted += () => {
                GermioLog.Write(message: "[Germio NoticeSystem] LevelStarted fired");
                // Phase 5.13: Changed from switching based on the Unity Scene name (e.g., "Level_1")
                // to displaying the 'name' property of the node in germio.json (e.g., "Level 1").
                // Decoupled the Unity Scene filename from the display name (the human-readable string shown in the UI).
                // Looking up the Node using the current_node id and displaying its name.
                string current_id = GameSystem.Store.Scenario.initial_state.current_node;
                Germio.Model.Node? node = GameSystem.Store.FindNode(node_id: current_id);
                if (node != null) {
                    MessageText.text = node.name;
                }
                // Waits 1.5 seconds, then shows the start message.
                Observable.Timer(TimeSpan.FromSeconds(1.5))
                    .Subscribe(onNext: _ => {
                        MessageText.text = MESSAGE_LEVEL_START;
                    }).AddTo(gameObjectComponent: this);
                // Waits 3 seconds, then clears the message.
                Observable.Timer(TimeSpan.FromSeconds(3.0))
                    .Subscribe(onNext: _ => {
                        MessageText.text = string.Empty;
                    }).AddTo(gameObjectComponent: this);
            };

            /// <summary>
            /// Calls the ability load handler for initialization.
            /// </summary>
            abilities_OnAwake();
        }

        // Start is called before the first frame update.
        void Start() {
            // hotfix: subscribed here, not in Awake. GameSystem.Store (_store) is
            // only assigned inside GameSystem's own Awake(); Unity does not
            // guarantee Awake() order across different GameObjects, so reading
            // GameSystem.Store from within THIS class's Awake() could throw a
            // NullReferenceException before this point ever ran — silently
            // skipping abilities_OnAwake() and everything after it, including
            // the Countable ability's Target/Point wiring. Start() is safe:
            // Unity guarantees every object's Awake() has already run by the
            // time any object's Start() runs.
            GameSystem.Store.NotifyRequested += (notify_id) => {
                if (GermioLog.Detailed) { GermioLog.Write(message: $"[Germio NoticeSystem] NotifyRequested fired, notify_id='{notify_id}'"); }
                int at = Array.IndexOf(array: _notice_ids, value: notify_id);
                if (at >= 0 && at < _notice_texts.Length) {
                    MessageText.text = _notice_texts[at];
                }
            };

            // Updates the UI with the latest game, vehicle, and FPS status.
            this.UpdateAsObservable()
                .Subscribe(onNext: _ => {
                    updateGameStatus();
                    updateVehicleStatus();
                    updateFpsStatus();
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// Calls the ability update handler for initialization.
            /// </summary>
            abilities_OnStart();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>
        /// Updates the game mode status display.
        /// </summary>
        void updateGameStatus() {
            // A text is made only when the mode is another one, and not in each frame (TASK-113).
            string? mode = GameSystem.Mode;
            if (_mode_told && mode == _mode_shown) { return; }
            _mode_shown = mode;
            _mode_told = true;
            ModeText.text = string.Format("Mode: {0}", mode);
            switch (mode) {
                case MODE_EASY: ModeText.color = Yellow; break;
                case MODE_NORMAL: ModeText.color = Green; break;
                case MODE_HARD: ModeText.color = Purple; break;
            }
        }

        /// <summary>
        /// Updates the vehicle status display.
        /// </summary>
        void updateVehicleStatus() {
        }

        /// <summary>
        /// Updates the FPS status display.
        /// </summary>
        void updateFpsStatus() {
            _frame_count++;
            _elapsed_time += Time.deltaTime;
            if (_elapsed_time >= 1.0f) {
                // With no one to see it, no text is made (TASK-113).
                if (FpsText.isActiveAndEnabled) {
                    float fps = 1.0f * _frame_count / _elapsed_time;
                    string fps_rate = $"FPS {fps.ToString(format: "F2")}";
                    FpsText.text = fps_rate;
                }
                _frame_count = 0;
                _elapsed_time = 0f;
            }
        }
    }
}