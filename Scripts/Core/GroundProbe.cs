// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>The ground ahead, as numbers. A distance of -1 means none was found.</summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public readonly struct GroundLook {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the numbers of the ground ahead.</summary>
        public GroundLook(float edge_distance, float gap_length, float next_height, float rise_distance, float rise_height, float drop_height = -1f) {
            EdgeDistance = edge_distance;
            GapLength = gap_length;
            NextHeight = next_height;
            RiseDistance = rise_distance;
            RiseHeight = rise_height;
            DropHeight = drop_height;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The first place with no ground under the feet, or -1.</summary>
        public float EdgeDistance { get; }

        /// <summary>From the edge to the next ground under the feet, or -1.</summary>
        public float GapLength { get; }

        /// <summary>That next ground less the height of the feet, or 0.</summary>
        public float NextHeight { get; }

        /// <summary>The first place where the ground is over the feet by more than RISE, or -1.</summary>
        public float RiseDistance { get; }

        /// <summary>That ground less the height of the feet, or 0.</summary>
        public float RiseHeight { get; }

        /// <summary>At the edge, the height of the feet less the ground there, or -1 when there is no edge or no ground under it.</summary>
        public float DropHeight { get; }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Walks from the feet the way the body faces, a small step at a time,
    /// and asks how high the ground is at each place. With no Unity: the
    /// height of the ground is given as a function.
    ///
    /// See TASK-102 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class GroundProbe {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The length of one step.</summary>
        public const float STEP = 0.05f;

        /// <summary>How far it walks.</summary>
        public const float REACH = 6f;

        /// <summary>How much lower than the feet ground may be and still be under the feet.</summary>
        public const float DROP = 0.5f;

        /// <summary>How much higher than the feet ground must be to be a rise.</summary>
        public const float RISE = 0.25f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Gives the numbers of the ground ahead.</summary>
        /// <param name="x">Where the feet are, across.</param>
        /// <param name="z">Where the feet are, ahead.</param>
        /// <param name="dir_x">The way faced, across.</param>
        /// <param name="dir_z">The way faced, ahead.</param>
        /// <param name="foot_y">How high the feet are.</param>
        /// <param name="ground_y">How high the ground is at a place, or null for no ground.</param>
        /// <returns>The numbers of the ground ahead.</returns>
        public static GroundLook Look(float x, float z, float dir_x, float dir_z, float foot_y, Func<float, float, float?> ground_y) {
            float length = (float) Math.Sqrt((dir_x * dir_x) + (dir_z * dir_z));
            if (length <= 0f) {
                return new GroundLook(edge_distance: -1f, gap_length: -1f, next_height: 0f, rise_distance: -1f, rise_height: 0f);
            }
            float way_x = dir_x / length;
            float way_z = dir_z / length;
            float edge = -1f;
            float gap = -1f;
            float next = 0f;
            float rise = -1f;
            float rise_height = 0f;
            float drop = -1f;
            int steps = (int) Math.Round(REACH / STEP);
            for (int i = 0; i <= steps; i++) {
                float distance = i * STEP;
                float? height = ground_y(x + (way_x * distance), z + (way_z * distance));
                bool under = height.HasValue && height.Value >= foot_y - DROP;
                if (rise < 0f && edge < 0f && height.HasValue && height.Value > foot_y + RISE) {
                    rise = distance;
                    rise_height = height.Value - foot_y;
                }
                if (edge < 0f) {
                    if (!under) {
                        edge = distance;
                        drop = height.HasValue ? foot_y - height.Value : -1f;
                    }
                    continue;
                }
                if (under) {
                    gap = distance - edge;
                    next = height!.Value - foot_y;
                    break;
                }
            }
            return new GroundLook(edge_distance: edge, gap_length: gap, next_height: next, rise_distance: rise, rise_height: rise_height, drop_height: drop);
        }
    }
}
