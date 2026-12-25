// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using UnityEngine;
using Germio.Core;

namespace Germio.Players {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Shifts a body by force, but never into a thing (germio TASK-116). To write a new place in the transform
    /// goes by the physics, so a body went through floors and walls that way. All code that shifts a body goes
    /// by this one place.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class BodyShift {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many things near the body are looked at.</summary>
        const int MOST_NEAR = 32;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        /// <summary>The things near the body. It is made once.</summary>
        static readonly Collider[] NEAR = new Collider[MOST_NEAR];

        /// <summary>What is on the body itself. It is made once.</summary>
        static readonly List<Collider> OWN = new();

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Shifts a body as far as there is room for it.</summary>
        /// <param name="self">The body.</param>
        /// <param name="way">The way, and how far.</param>
        /// <returns>True when it went all the way.</returns>
        public static bool Go(GameObject self, Vector3 way) {
            Collider? shape = findShape(self: self);
            Transform place = self.transform;
            if (shape == null) {
                place.position += way;
                return true;
            }
            int turns = ShiftRoom.Turns(far: way.magnitude);
            Vector3 step = turns > 0 ? way / turns : Vector3.zero;
            for (int i = 0; i < turns; i++) {
                if (!hasRoom(shape: shape, at: place.position, step: step, rotation: place.rotation)) {
                    return false;
                }
                place.position += step;
            }
            return true;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>Finds what the body is run into with.</summary>
        /// <param name="self">The body.</param>
        static Collider? findShape(GameObject self) {
            self.GetComponents(results: OWN);
            for (int i = 0; i < OWN.Count; i++) {
                if (OWN[i].enabled && !OWN[i].isTrigger && OWN[i].attachedRigidbody != null) {
                    return OWN[i];
                }
            }
            return null;
        }

        /// <summary>Says if the body does not go deeper into anything by one short step.</summary>
        /// <param name="shape">What the body is run into with.</param>
        /// <param name="at">Where the body is.</param>
        /// <param name="step">The step.</param>
        /// <param name="rotation">Which way it is turned.</param>
        static bool hasRoom(Collider shape, Vector3 at, Vector3 step, Quaternion rotation) {
            Vector3 middle = at + step + (shape.bounds.center - shape.attachedRigidbody.position);
            int count = Physics.OverlapBoxNonAlloc(middle, shape.bounds.extents + Vector3.one * ShiftRoom.SHORT, NEAR, Quaternion.identity, Physics.AllLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++) {
                Collider other = NEAR[i];
                if (other.attachedRigidbody == shape.attachedRigidbody || Physics.GetIgnoreCollision(shape, other) || Physics.GetIgnoreLayerCollision(shape.gameObject.layer, other.gameObject.layer)) {
                    continue;
                }
                float before = readDepth(shape: shape, at: at, rotation: rotation, other: other);
                float after = readDepth(shape: shape, at: at + step, rotation: rotation, other: other);
                if (!ShiftRoom.Allows(before: before, after: after)) {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Gives how deep the body is in a thing at a place.</summary>
        /// <param name="shape">What the body is run into with.</param>
        /// <param name="at">Where the body is.</param>
        /// <param name="rotation">Which way it is turned.</param>
        /// <param name="other">The thing.</param>
        static float readDepth(Collider shape, Vector3 at, Quaternion rotation, Collider other) {
            Transform place = other.transform;
            return Physics.ComputePenetration(shape, at, rotation, other, place.position, place.rotation, out _, out float depth) ? depth : 0f;
        }
    }
}
