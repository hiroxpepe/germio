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
    /// Plays the game by itself, from the title to the ending (TASK-111). In a level, it plays back
    /// `Logs/germio_master_&lt;scene&gt;.tsv` by the time of the level; at the clear and in the first
    /// scene (the title), it presses the a button every 0.5 seconds of the real time; in any other
    /// scene (the ending), it does nothing, and the run ends.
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
            if (_player != null && !_player.Done) {
                _set.Tick(held: _player.Step(time: Time.timeSinceLevelLoad));
                return;
            }
            if (_player != null && !_done) {
                Debug.Log(MARK + "done scene=" + SceneManager.GetActiveScene().name + " time=" + Time.timeSinceLevelLoad + "; pressing a");
                _done = true;
                _beat = new ButtonBeat(every: BEAT_SECONDS);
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
            _beat = null;
            _done = false;
            _scenes++;
            string path = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Logs", "germio_master_" + scene.name + ".tsv"));
            bool has_trace = File.Exists(path) && FindFirstObjectByType<Human>() != null;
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
    }
}
#endif
