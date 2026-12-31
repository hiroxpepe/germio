// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using UnityEngine;
using static UnityEngine.GameObject;
using static UnityEngine.Mathf;
using UniRx;
using UniRx.Triggers;
using Germio;
using Germio.Core;
using Germio.Systems;
using static Germio.Env;

namespace Germio.Triggers {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Represents a home object in the game and manages player and vehicle interactions.
    /// On contact, emits the "home_touched" signal to <see cref="Bus"/>
    /// so that scene transitions are driven by the JSON config (Strangler Fig Pattern).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class Home : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>
        /// The signal of a home whose scene gives no other.
        /// </summary>
        const string TOUCHED = "home_touched";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>
        /// Indicates whether this object is currently moving.
        /// </summary>
        [SerializeField] bool _move = false;

        /// <summary>
        /// The signal that is sent on contact. A game may give its own.
        /// </summary>
        [SerializeField] string _signal_id = TOUCHED;

        /// <summary>
        /// Holds a reference to the game system instance.
        /// </summary>
        GameSystem _game_system = null!;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>
        /// Sends the signal to the rules.
        /// </summary>
        void send() {
            _game_system.Bus?.Publish(signal_id: _signal_id);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // update Methods

        // Awake is called when the script instance is being loaded.
        void Awake() {
            /// <summary>
            /// Initializes the game system reference when the script instance is loaded.
            /// </summary>
            _game_system = Find(name: GAME_SYSTEM).Get<GameSystem>();
        }

        // Start is called before the first frame update.
        void Start() {
            /// <summary>
            /// Handles movement and collision events for the home object.
            /// </summary>
            // Saves the original y position of the object.
            float original_position = transform.position.y;
            // Updates the object's position if moving.
            this.UpdateAsObservable()
                .Where(predicate: _ =>
                    _move)
                .Subscribe(onNext: _ => {
                    const int SPEED = 5; const float DISTANCE = 0.3f;
                    transform.position = new(
                        x: transform.position.x,
                        y: original_position + PingPong(Time.time / SPEED, DISTANCE),
                        z: transform.position.z
                    );
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// Sends the signal for each touch of the player, or of a machine. What comes of it is in germio.json.
            /// </summary>
            this.OnCollisionEnterAsObservable()
                .Where(predicate: x =>
                    x.Like(type: PLAYER_TYPE) || x.Like(type: VEHICLE_TYPE))
                .Subscribe(onNext: _ => {
                    send();
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// The same for a home that one can go into.
            /// </summary>
            this.OnTriggerEnterAsObservable()
                .Where(predicate: x =>
                    x.Like(type: PLAYER_TYPE) || x.Like(type: VEHICLE_TYPE))
                .Subscribe(onNext: _ => {
                    send();
                }).AddTo(gameObjectComponent: this);
        }
    }
}
