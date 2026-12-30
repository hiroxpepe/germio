// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Vector3;
using UniRx;
using UniRx.Triggers;
using Germio;
using Germio.Core;

namespace Germio.Systems {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Controls the camera system, including rotation and transparency effects.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class CameraSystem : InputMapper {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // References [bool => is+adjective, has+past participle, can+verb prototype, triad verb]

        /// <summary>
        /// Gets the horizontal axis object for camera rotation.
        /// </summary>
        [SerializeField] GameObject _horizontal_axis;

        /// <summary>
        /// Gets the vertical axis object for camera rotation.
        /// </summary>
        [SerializeField] GameObject _vertical_axis;

        /// <summary>
        /// Gets the main camera object.
        /// </summary>
        [SerializeField] GameObject _main_camera;

        /// <summary>
        /// Gets the target object for camera focus.
        /// </summary>
        [SerializeField] GameObject _look_target;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>
        /// The materials of the piece that is made transparent, in a list made once (TASK-113).
        /// </summary>
        readonly List<Material> _materials = new(capacity: 16);

        /// <summary>
        /// Gets the default local position of the camera.
        /// </summary>
        Vector3 _default_local_position;

        /// <summary>
        /// How far the look is turned down from the front, in degrees. Below zero is up.
        /// </summary>
        float _pitch;

        /// <summary>
        /// Gets the default local rotation of the camera.
        /// </summary>
        Quaternion _default_local_rotation;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // update Methods

        // Start is called before the first frame update.
        new void Start() {
            base.Start();

            /// <summary>
            /// Saves the camera's default local position and rotation.
            /// </summary>
            _default_local_position = transform.localPosition;
            _default_local_rotation = transform.localRotation;

            /// <summary>
            /// Enables or resets the look-around camera mode.
            /// </summary>
            this.UpdateAsObservable()
                .Subscribe(_ => {
                    if (X_Button.isPressed) {
                        Look = true;
                        lookAround();
                    } else if (Look) {
                        // Not by the release: it is not seen when the pad goes, or another one is read (TASK-117).
                        resetLookAround();
                        Look = false;
                    }
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// Rotates the camera view each frame.
            /// </summary>
            this.UpdateAsObservable()
                .Subscribe(onNext: _ => {
                    rotateView();
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// Resets the camera view to its default state.
            /// </summary>
            this.UpdateAsObservable()
                .Where(predicate: _ => 
                    RightStick_Button.wasPressedThisFrame)
                .Subscribe(onNext: _ => {
                    resetRotateView();
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// Makes a wall, a ground or a block transparent when the camera collides with it. The names were read before play (TASK-113).
            /// </summary>
            PieceBook.ReadAll();
            this.OnTriggerEnterAsObservable()
                .Where(predicate: x => 
                    PieceBook.Of(one: x.gameObject) != PieceKind.None)
                .Subscribe(onNext: x => {
                    fade(piece: x, transparent: true);
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// Restores it to opaque when the camera leaves it.
            /// </summary>
            this.OnTriggerExitAsObservable()
                .Where(predicate: x => 
                    PieceBook.Of(one: x.gameObject) != PieceKind.None)
                .Subscribe(onNext: x => {
                    fade(piece: x, transparent: false);
                }).AddTo(gameObjectComponent: this);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>
        /// Makes all materials of a piece transparent, or opaque again.
        /// </summary>
        /// <param name="piece">The piece.</param>
        /// <param name="transparent">If it is to be seen through.</param>
        void fade(Collider piece, bool transparent) {
            piece.gameObject.Get<MeshRenderer>().GetMaterials(_materials);
            for (int i = 0; i < _materials.Count; i++) {
                if (transparent) {
                    _materials[i].ToTransparent();
                } else {
                    _materials[i].ToOpaque();
                }
            }
        }

        /// <summary>
        /// Rotates the camera view based on the input.
        /// </summary>
        void rotateView() {
            const float ADJUST = 120.0f;
            Vector3 player_position = transform.parent.gameObject.transform.position;
            // Rotate left.
            if (RightStick_Left_Button.isPressed) {
                transform.RotateAround(point: player_position, axis: up, angle: 1.0f * ADJUST * Time.deltaTime);
            }
            // Rotate right.
            else if (RightStick_Right_Button.isPressed) {
                transform.RotateAround(point: player_position, axis: up, angle: -1.0f * ADJUST * Time.deltaTime);
            }
        }

        /// <summary>
        /// Resets the camera view to its default position and rotation.
        /// </summary>
        void resetRotateView() {
            transform.localPosition = _default_local_position;
            transform.localRotation = _default_local_rotation;
        }

        /// <summary>
        /// Resets the camera and the look-around state to its initial values.
        /// </summary>
        void resetLookAround() {
            transform.localPosition = _default_local_position;
            transform.localRotation = _default_local_rotation;
            _horizontal_axis.transform.localRotation = new Quaternion(x: 0f, y: 0f, z: 0f, w: 0f);
            _vertical_axis.transform.localRotation = new Quaternion(x: 0f, y: 0f, z: 0f, w: 0f);
            _pitch = 0f;
        }

        /// <summary>
        /// Allows the player to look around using the up, down, left, and right buttons.
        /// </summary>
        void lookAround() {
            const float ADJUST = 80.0f;
            transform.localEulerAngles = new(x: 0f, y: 0f, z: 0f); // Keep the camera system horizontally fixed.
            // Look up.
            if (Up_Button.isPressed) {
                turnVertical(turn: -1.0f * Time.deltaTime * ADJUST);
            }
            // Look down.
            else if (Down_Button.isPressed) {
                turnVertical(turn: 1.0f * Time.deltaTime * ADJUST);
            }
            // Look left.
            if (Left_Button.isPressed) {
                _horizontal_axis.transform.Rotate(xAngle: 0f, yAngle: -1.0f * Time.deltaTime * ADJUST, zAngle: 0f);
            }
            // Look right.
            else if (Right_Button.isPressed) {
                _horizontal_axis.transform.Rotate(xAngle: 0f, yAngle: 1.0f * Time.deltaTime * ADJUST, zAngle: 0f);
            }
            // Moves the camera towards the character's eyes if it's too close.
            if (transform.localPosition.z < 0.1f) {
                transform.localPosition += new Vector3(x: 0f,  y: -0.01f, z: 0.075f * Time.deltaTime * ADJUST);
            }
        }

        /// <summary>
        /// Turns the look up or down, and stops before it is straight over or under the head.
        /// </summary>
        /// <param name="turn">The turn in degrees. Below zero is up.</param>
        void turnVertical(float turn) {
            const float PITCH_MOST = 80.0f;
            _pitch = Mathf.Clamp(value: _pitch + turn, min: -PITCH_MOST, max: PITCH_MOST);
            _vertical_axis.transform.localRotation = Quaternion.Euler(x: _pitch, y: 0f, z: 0f);
        }
    }
}