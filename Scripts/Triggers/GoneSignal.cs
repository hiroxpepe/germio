// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using UnityEngine;
using static UnityEngine.GameObject;
using Germio;
using Germio.Systems;
using static Germio.Env;

namespace Germio.Triggers {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Sends a signal when its object goes away in the middle of a play: when it is taken out of the scene, or is not active any more.
    /// The end of a scene, and the end of the game, are no signal.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class GoneSignal : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // References [bool => is+adjective, has+past participle, can+verb prototype, triad verb]

        /// <summary>
        /// The signal, such as "enemy_gone".
        /// </summary>
        [SerializeField] string _signal_id = string.Empty;

        /// <summary>
        /// Holds a reference to the game system instance. Null till the scene has begun.
        /// </summary>
        GameSystem? _game_system;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // update Methods

        // Start is called before the first frame update.
        void Start() {
            _game_system = Find(name: GAME_SYSTEM).Get<GameSystem>();
        }

        // OnDisable is called when the object is not active any more, and before it is taken out.
        void OnDisable() {
            if (_game_system is null || _game_system.IsLeaving || !gameObject.scene.isLoaded) { return; }
            _game_system.Bus?.Publish(signal_id: _signal_id);
        }
    }
}
