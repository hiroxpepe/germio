// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using UnityEngine;
using static UnityEngine.GameObject;
using UniRx;
using UniRx.Triggers;
using Germio;
using Germio.Systems;
using static Germio.Env;

namespace Germio.Triggers {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Sends a signal when it is touched. The game gives the signal its name, and its germio.json says what comes of it.
    /// An object may have two of these, so that the player and an enemy send signals of their own.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class TouchSignal : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // References [bool => is+adjective, has+past participle, can+verb prototype, triad verb]

        /// <summary>
        /// The signal, such as "coin_touched".
        /// </summary>
        [SerializeField] string _signal_id = string.Empty;

        /// <summary>
        /// Whose touch counts: the start of the names, such as "Player".
        /// </summary>
        [SerializeField] string[] _who = { PLAYER_TYPE };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // update Methods

        // Start is called before the first frame update.
        void Start() {
            GameSystem game_system = Find(name: GAME_SYSTEM).Get<GameSystem>();

            this.OnTriggerEnterAsObservable()
                .Where(predicate: x => isOne(other: x.gameObject))
                .Subscribe(onNext: _ => game_system.Bus?.Publish(signal_id: _signal_id)).AddTo(gameObjectComponent: this);

            this.OnCollisionEnterAsObservable()
                .Where(predicate: x => isOne(other: x.gameObject))
                .Subscribe(onNext: _ => game_system.Bus?.Publish(signal_id: _signal_id)).AddTo(gameObjectComponent: this);
        }

        /// <summary>
        /// True when the touch of this object counts.
        /// </summary>
        bool isOne(GameObject other) {
            foreach (string type in _who) {
                if (other.Like(type: type)) { return true; }
            }
            return false;
        }
    }
}
