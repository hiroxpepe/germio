// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

#if UNITY_5_3_OR_NEWER
using System;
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
    /// The trace of a play by the master (TASK-110): put in the scene, it stays when a scene
    /// is loaded again. In each scene it finds the Human, and puts one line a frame into
    /// Logs/germio_trace_scene_date-time.tsv in the folder of the project, and a line in the
    /// console at each change. It makes no choice, and changes nothing in the play.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class PlayTrace : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The start of each line in the console.</summary>
        const string MARK = "[Germio Trace] ";

        /// <summary>How far under the feet a line looks for what is under them.</summary>
        const float UNDER_FAR = 0.5f;

        /// <summary>The name of the object that carries the trace across scenes.</summary>
        const string CARRIER = "PlayTrace";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // static Fields

        /// <summary>The one trace that runs.</summary>
        static PlayTrace? _one;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The file of the scene.</summary>
        StreamWriter? _writer;

        /// <summary>The body.</summary>
        Human? _human;

        /// <summary>The body of the body.</summary>
        Rigidbody? _body;

        /// <summary>The frames of this scene.</summary>
        int _frame;

        /// <summary>What was said last in the console.</summary>
        int _held = -1;
        bool _grounded;
        bool _climbing;
        string _under = "";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Methods [verb]

        void Awake() {
            if (_one != null) {
                Destroy(this);
                return;
            }
            if (gameObject.name != CARRIER) {
                // Put on another object (as the Human): a carrier of its own is made, so the
                // object it was put on is not kept across scenes.
                new GameObject(CARRIER).AddComponent<PlayTrace>();
                Destroy(this);
                return;
            }
            _one = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += onLoaded;
        }

        void Update() {
            if (_writer == null) {
                begin(scene: SceneManager.GetActiveScene());
            }
            if (_writer == null || _human == null) {
                return;
            }
            Transform place = _human.transform;
            Vector3 speed = _body != null ? _body.linearVelocity : Vector3.zero;
            var state = _human.TraceState;
            int held = _human.Held();
            string under = underOf(position: place.position);
            float camera_way = Camera.main != null ? Camera.main.transform.eulerAngles.y : 0f;
            _writer.WriteLine(PlayTraceLine.Of(frame: _frame, time: Time.timeSinceLevelLoad, held: held, x: place.position.x, y: place.position.y, z: place.position.z, way: place.eulerAngles.y, speed_x: speed.x, speed_y: speed.y, speed_z: speed.z, grounded: state.Grounded, climbing: state.Climbing, pushing: state.Pushing, facing: state.Facing, under: under, camera_way: camera_way));
            if (held != _held) {
                Debug.Log(MARK + "held " + ButtonSet.NamesOf(held: held) + " frame=" + _frame + " at " + place.position);
                _held = held;
            }
            if (state.Grounded != _grounded) {
                Debug.Log(MARK + (state.Grounded ? "grounded" : "in the air") + " frame=" + _frame + " at " + place.position);
                _grounded = state.Grounded;
            }
            if (state.Climbing != _climbing) {
                Debug.Log(MARK + (state.Climbing ? "climbing" : "climb end") + " frame=" + _frame + " at " + place.position);
                _climbing = state.Climbing;
            }
            if (under != _under) {
                Debug.Log(MARK + "under " + (under.Length > 0 ? under : "none") + " frame=" + _frame + " at " + place.position);
                _under = under;
            }
            _frame++;
        }

        void OnDestroy() {
            if (_one != this) {
                return;
            }
            _one = null;
            SceneManager.sceneLoaded -= onLoaded;
            end();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>A new scene: the old file ends, and a new one starts.</summary>
        void onLoaded(UnityScene scene, LoadSceneMode mode) {
            begin(scene: scene);
        }

        /// <summary>Starts the file of a scene, with the Human of the scene.</summary>
        void begin(UnityScene scene) {
            end();
            _human = FindFirstObjectByType<Human>();
            _body = _human != null ? _human.GetComponent<Rigidbody>() : null;
            _frame = 0;
            _held = -1;
            _under = "";
            string folder = Path.Combine(Application.dataPath, "..", "Logs");
            Directory.CreateDirectory(folder);
            string path = Path.GetFullPath(Path.Combine(folder, "germio_trace_" + scene.name + "_" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".tsv"));
            _writer = new StreamWriter(path, false);
            _writer.AutoFlush = true;
            _writer.WriteLine(PlayTraceLine.HEAD);
            Debug.Log(MARK + "start scene=" + scene.name + " human=" + (_human != null ? _human.name : "none") + " file=" + path);
        }

        /// <summary>Ends the file of the scene.</summary>
        void end() {
            if (_writer == null) {
                return;
            }
            Debug.Log(MARK + "end frames=" + _frame);
            _writer.Dispose();
            _writer = null;
        }

        /// <summary>The name of what is under the feet, by a line cast down; "" when none.</summary>
        string underOf(Vector3 position) {
            RaycastHit[] hits = Physics.RaycastAll(position + (Vector3.up * 0.1f), Vector3.down, UNDER_FAR, ~0, QueryTriggerInteraction.Ignore);
            float nearest = float.MaxValue;
            string name = "";
            foreach (RaycastHit hit in hits) {
                if (hit.collider.transform.IsChildOf(_human!.transform) || hit.distance >= nearest) {
                    continue;
                }
                nearest = hit.distance;
                name = hit.collider.gameObject.name;
            }
            return name;
        }
    }
}
#endif
