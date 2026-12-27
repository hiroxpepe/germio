// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using UnityEngine;
using UnityEngine.InputSystem.OnScreen;
using Germio.Core;

namespace Germio {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Keeps a button of a phone from a finger that was on the glass before the scene began. The finger has
    /// to go and come again to press it. A new finger presses it at once.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class ButtonWait : MonoBehaviour, ICanvasRaycastFilter {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>
        /// Two places on the glass that are nearer than this are the same one.
        /// </summary>
        const float SAME = 1f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>
        /// The fingers that were there.
        /// </summary>
        readonly OldFingers _old = new();

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Puts it on all buttons that have to wait. It has to be called before the first frame of the scene.
        /// </summary>
        /// <param name="buttons">What holds the buttons of the phone.</param>
        public static void PutOn(GameObject buttons) {
            foreach (OnScreenButton button in buttons.GetComponentsInChildren<OnScreenButton>(includeInactive: true)) {
                if (OldFingers.Waits(control_path: button.controlPath) && !button.TryGetComponent(component: out ButtonWait _)) {
                    button.gameObject.AddComponent<ButtonWait>();
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>
        /// True when a finger is on the glass, and was put there before this frame.
        /// </summary>
        /// <param name="id">The number of the finger.</param>
        static bool isThere(int id) {
            for (int i = 0; i < Input.touchCount; i++) {
                Touch touch = Input.GetTouch(index: i);
                if (touch.fingerId == id) {
                    return touch.phase is TouchPhase.Moved or TouchPhase.Stationary;
                }
            }
            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>
        /// Unity asks this for each finger that is over the button. False means that the button is not there for it.
        /// </summary>
        /// <param name="at">Where the finger is.</param>
        /// <param name="camera">The camera of the canvas.</param>
        bool ICanvasRaycastFilter.IsRaycastLocationValid(Vector2 at, Camera camera) {
            for (int i = 0; _old.Any && i < Input.touchCount; i++) {
                Touch touch = Input.GetTouch(index: i);
                if (touch.phase != TouchPhase.Began && _old.IsOld(id: touch.fingerId) && (touch.position - at).sqrMagnitude < SAME) {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Takes in the fingers that are there now.
        /// </summary>
        void Awake() {
            for (int i = 0; i < Input.touchCount; i++) {
                Touch touch = Input.GetTouch(index: i);
                if (touch.phase != TouchPhase.Began) {
                    _old.Add(id: touch.fingerId);
                }
            }
        }

        /// <summary>
        /// Looks which of them are still there. When all have gone there is nothing more to do in this scene.
        /// </summary>
        void Update() {
            _old.Step(is_there: isThere);
            enabled = _old.Any;
        }
    }
}
