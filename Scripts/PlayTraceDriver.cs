// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

#if UNITY_5_3_OR_NEWER
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityScene = UnityEngine.SceneManagement.Scene;
using Germio.Core;
using Germio.Players;

namespace Germio {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Plays back a trace of the master in each scene, by the time of the level (TASK-111).
    /// It reads `Logs/germio_master_&lt;scene&gt;.tsv` and gives its buttons to every InputMapper
    /// of the scene, so the game plays by itself. With no file, it does nothing in that scene.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [DefaultExecutionOrder(-100)]
    public class PlayTraceDriver : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const string MARK = "[Germio Driver] ";

        const string CARRIER = "PlayTraceDriver";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // static Fields

        static PlayTraceDriver? _one;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        PlayTracePlayer? _player;

        ButtonSet? _set;

        bool _begun;

        bool _done;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // update Methods

        void Awake() {
            if (_one != null) {
                Destroy(this);
                return;
            }
            if (gameObject.name != CARRIER) {
                // Put on another object (as the Human): a carrier of its own is made, so the
                // object it was put on is not kept across scenes.
                new GameObject(CARRIER).AddComponent<PlayTraceDriver>();
                Destroy(this);
                return;
            }
            _one = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += onLoaded;
        }

        void Update() {
            if (!_begun) {
                begin(scene: SceneManager.GetActiveScene());
            }
            if (_player == null || _set == null) {
                return;
            }
            _set.Tick(held: _player.Step(time: Time.timeSinceLevelLoad));
            if (_player.Done && !_done) {
                Debug.Log(MARK + "done scene=" + SceneManager.GetActiveScene().name + " time=" + Time.timeSinceLevelLoad);
                _done = true;
            }
        }

        void OnDestroy() {
            if (_one != this) {
                return;
            }
            _one = null;
            SceneManager.sceneLoaded -= onLoaded;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        void onLoaded(UnityScene scene, LoadSceneMode mode) {
            begin(scene: scene);
        }

        void begin(UnityScene scene) {
            _begun = true;
            _player = null;
            _set = null;
            _done = false;
            string path = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Logs", "germio_master_" + scene.name + ".tsv"));
            if (!File.Exists(path) || FindFirstObjectByType<Human>() == null) {
                Debug.Log(MARK + "none scene=" + scene.name + " file=" + (File.Exists(path) ? "found" : "missing") + " " + path);
                return;
            }
            _player = new PlayTracePlayer(text: File.ReadAllText(path));
            _set = new ButtonSet();
            InputMapper[] mappers = FindObjectsByType<InputMapper>(FindObjectsSortMode.None);
            foreach (InputMapper mapper in mappers) {
                mapper.UseButtonSet(set: _set);
            }
            Debug.Log(MARK + "start scene=" + scene.name + " lines=" + _player.Count + " mappers=" + mappers.Length + " file=" + path);
        }
    }
}
#endif
