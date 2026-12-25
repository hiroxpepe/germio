// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using UnityEngine;
using UnityEngine.SceneManagement;
using Germio.Core;

namespace Germio {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The kinds of all pieces of the scene that is played (germio TASK-113). The names are read before
    /// play, one time for a scene, and all bodies and cameras ask the same book.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class PieceBook {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        /// <summary>
        /// The kinds by the ids of the objects.
        /// </summary>
        static PieceKinds _kinds = new();

        /// <summary>
        /// The scene that was read.
        /// </summary>
        static int _scene;

        /// <summary>
        /// A value indicating whether a scene was read.
        /// </summary>
        static bool _read;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Reads the names of all that can be touched, when it was not done for this scene.
        /// </summary>
        public static void ReadAll() {
            int scene = SceneManager.GetActiveScene().handle;
            if (_read && scene == _scene) {
                return;
            }
            _kinds = new PieceKinds();
            _scene = scene;
            _read = true;
            foreach (Collider one in Object.FindObjectsByType<Collider>(FindObjectsInactive.Include, FindObjectsSortMode.None)) {
                take(one: one.gameObject);
                // A touch gives the object of the rigidbody, when there is one.
                if (one.attachedRigidbody != null) {
                    take(one: one.attachedRigidbody.gameObject);
                }
            }
        }

        /// <summary>
        /// Gives the kind of an object. The name is read only when the object was made in play, at its first touch.
        /// </summary>
        /// <param name="one">The object.</param>
        public static PieceKind Of(GameObject one) {
            return _kinds.TryGet(id: one.GetInstanceID(), kind: out PieceKind kind) ? kind : take(one: one);
        }

        /// <summary>
        /// Says if an object is a ground or a block.
        /// </summary>
        /// <param name="one">The object.</param>
        public static bool IsFloor(GameObject one) {
            return (Of(one: one) & (PieceKind.Ground | PieceKind.Block)) != 0;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>
        /// Forgets all before a new play, since the editor may keep the fields from the play before.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void forget() {
            _kinds = new PieceKinds();
            _read = false;
        }

        /// <summary>
        /// Reads the name of one object, and puts its kind in the book.
        /// </summary>
        /// <param name="one">The object.</param>
        static PieceKind take(GameObject one) {
            PieceKind kind = PieceKinds.Read(name: one.name);
            _kinds.Add(id: one.GetInstanceID(), kind: kind);
            return kind;
        }
    }
}
