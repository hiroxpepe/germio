// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The frames at which pictures are taken: for each moment of choice, its
    /// frame less each number of a given list, no less than 0.
    ///
    /// See TASK-102 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class PlayShotFrames {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Fields

        /// <summary>How many frames before a choice pictures are taken.</summary>
        public static readonly int[] BEFORE = { 60, 30, 0 };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Gives the frames, each once, from the first to the last.</summary>
        /// <param name="decisions">The moments of choice.</param>
        /// <param name="before">How many frames before each choice.</param>
        /// <returns>The frames.</returns>
        public static int[] Of(IReadOnlyList<PlayDecision> decisions, int[] before) {
            var frames = new SortedSet<int>();
            foreach (PlayDecision one in decisions) {
                foreach (int back in before) {
                    frames.Add(System.Math.Max(0, one.Frame - back));
                }
            }
            var all = new int[frames.Count];
            frames.CopyTo(all);
            return all;
        }
    }
}
