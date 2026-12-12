// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The record of one play: which of the 19 buttons were held, frame by
    /// frame, kept as runs of frames with the same buttons held. It is the
    /// data of the file `Assets/StreamingAssets/plays/<name>.json`.
    ///
    /// See TASK-101 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [UnityEngine.Scripting.Preserve]
    public class PlayRecord {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The shape of the file. Only 1 is known.</summary>
        public int schema_version { get; set; } = 1;

        /// <summary>The name of the scene the play was made in.</summary>
        public string scene { get; set; } = "";

        /// <summary>The time of one frame, in seconds.</summary>
        public double frame_seconds { get; set; }

        /// <summary>The runs, in the order they were played.</summary>
        public List<PlayRun> runs { get; set; } = new List<PlayRun>();
    }

    /// <summary>
    /// A number of frames, one after the other, with the same buttons held.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [UnityEngine.Scripting.Preserve]
    public class PlayRun {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How many frames this run takes.</summary>
        public int frames { get; set; }

        /// <summary>The names of the buttons held, from `ButtonSet.NAMES`.</summary>
        public List<string> held { get; set; } = new List<string>();
    }
}
