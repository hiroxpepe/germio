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
using Germio.Systems;

namespace Germio {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Plays the game by itself, from the title to the ending (TASK-111). In a level, it plays back
    /// `Logs/germio_master_&lt;scene&gt;.tsv` by the place of the Human (or `Logs/germio_check_&lt;scene&gt;.tsv`, when it is there); at the clear (HomeReturned of the
    /// GameSystem) and in the first scene (the title), it presses the a button every 0.5 seconds of
    /// the real time; in any other scene (the ending), it does nothing, and the run ends.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [DefaultExecutionOrder(-100)]
    public class PlayTraceDriver : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const string MARK = "[Germio Driver] ";

        const string CARRIER = "PlayTraceDriver";

        const double BEAT_SECONDS = 0.5;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // static Fields

        static PlayTraceDriver? _one;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        PlayTracePlayer? _player;

        ButtonSet? _set;

        ButtonBeat? _beat;

        bool _begun;

        bool _done;

        int _scenes;

        Human? _human;

        GameSystem? _game;

        bool _cleared;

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
            if (_set == null) {
                return;
            }
            if (_player != null && _human != null && !_cleared) {
                Vector3 place = _human.transform.position;
                _set.Tick(held: _player.Step(time: Time.timeSinceLevelLoad, x: place.x, y: place.y, z: place.z));
                if (_player.Done && !_done) {
                    Debug.Log(MARK + "trace done scene=" + SceneManager.GetActiveScene().name + " time=" + Time.timeSinceLevelLoad + " at " + place + "; going on with the last way");
                    _done = true;
                }
                return;
            }
            if (_beat != null) {
                _set.Tick(held: _beat.Step(time: Time.unscaledTime) ? 1 << ButtonSet.IndexOf(name: "a") : 0);
            }
        }

        void OnDestroy() {
            if (_one != this) {
                return;
            }
            _one = null;
            SceneManager.sceneLoaded -= onLoaded;
            if (_game != null) {
                _game.HomeReturned -= onHome;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        void onLoaded(UnityScene scene, LoadSceneMode mode) {
            begin(scene: scene);
        }

        void onHome() {
            if (_player == null || _cleared) {
                return;
            }
            _cleared = true;
            _beat = new ButtonBeat(every: BEAT_SECONDS);
            Debug.Log(MARK + "clear scene=" + SceneManager.GetActiveScene().name + " time=" + Time.timeSinceLevelLoad + "; pressing a");
        }

        void begin(UnityScene scene) {
            _begun = true;
            _player = null;
            _set = null;
            _beat = null;
            _done = false;
            _cleared = false;
            _scenes++;
            if (_game != null) {
                _game.HomeReturned -= onHome;
            }
            _game = FindFirstObjectByType<GameSystem>();
            if (_game != null) {
                _game.HomeReturned += onHome;
            }
            _human = FindFirstObjectByType<Human>();
            string path = traceOf(start: "germio_check_", scene: scene);
            if (!File.Exists(path)) {
                path = traceOf(start: "germio_master_", scene: scene);
            }
            bool has_trace = File.Exists(path) && _human != null;
            if (!has_trace && _scenes > 1) {
                Debug.Log(MARK + "end of the run scene=" + scene.name);
                return;
            }
            _set = new ButtonSet();
            InputMapper[] mappers = FindObjectsByType<InputMapper>(FindObjectsSortMode.None);
            foreach (InputMapper mapper in mappers) {
                mapper.UseButtonSet(set: _set);
            }
            if (has_trace) {
                _player = new PlayTracePlayer(text: File.ReadAllText(path));
                Debug.Log(MARK + "start scene=" + scene.name + " way=trace lines=" + _player.Count + " mappers=" + mappers.Length + " file=" + path);
                return;
            }
            _beat = new ButtonBeat(every: BEAT_SECONDS);
            Debug.Log(MARK + "start scene=" + scene.name + " way=press a mappers=" + mappers.Length);
        }

        /// <summary>The trace file of a scene, by the start of its name.</summary>
        static string traceOf(string start, UnityScene scene) {
            return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Logs", start + scene.name + ".tsv"));
        }
    }
}
#endif
