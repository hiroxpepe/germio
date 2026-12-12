// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using System.Globalization;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Helps to fill a <see cref="PlayLookShot"/>: the choices made after a
    /// picture, and the name of its file.
    ///
    /// See TASK-104 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class PlayLookShots {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many frames after a picture its choices are taken from.</summary>
        public const int REACH = 60;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// The choices from <paramref name="frame"/> to <paramref name="frame"/> + <see cref="REACH"/>,
        /// both ends in, in the order of <paramref name="decisions"/>.
        /// </summary>
        public static List<PlayLookChoice> Ahead(IReadOnlyList<PlayDecision> decisions, int frame) {
            var found = new List<PlayLookChoice>();
            foreach (PlayDecision one in decisions) {
                if (one.Frame >= frame && one.Frame <= frame + REACH) {
                    found.Add(new PlayLookChoice { frames_after = one.Frame - frame, button = one.Button, pressed = one.Pressed });
                }
            }
            return found;
        }

        /// <summary>The name of the picture file: the record, the frame in six figures, and `.txt`.</summary>
        public static string PictureName(string record, int frame) {
            return record + "_" + frame.ToString("D6", CultureInfo.InvariantCulture) + ".txt";
        }
    }
}
