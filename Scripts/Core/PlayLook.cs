// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The numbers of each picture taken while a record plays back: what the
    /// master saw just before a choice. It is the data of the file
    /// `Assets/StreamingAssets/plays/<name of the record>.look.json`.
    ///
    /// See TASK-104 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [UnityEngine.Scripting.Preserve]
    public class PlayLook {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The shape of the file. Only 1 is known.</summary>
        public int schema_version { get; set; } = 1;

        /// <summary>The name of the scene the record was made in.</summary>
        public string scene { get; set; } = "";

        /// <summary>The time of one frame, in seconds.</summary>
        public double frame_seconds { get; set; }

        /// <summary>The pictures, from the first frame to the last.</summary>
        public List<PlayLookShot> shots { get; set; } = new List<PlayLookShot>();
    }

    /// <summary>
    /// One picture and its numbers.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [UnityEngine.Scripting.Preserve]
    public class PlayLookShot {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The frame the picture was taken at.</summary>
        public int frame { get; set; }

        /// <summary>The name of the picture file, a PNG kept as base64 text.</summary>
        public string picture { get; set; } = "";

        /// <summary>Where the body is: x, y, z.</summary>
        public List<float> place { get; set; } = new List<float>();

        /// <summary>The way the body faces, as length 1: x, y, z.</summary>
        public List<float> face { get; set; } = new List<float>();

        /// <summary>How fast the body goes: x, y, z.</summary>
        public List<float> speed { get; set; } = new List<float>();

        /// <summary>Whether the body is on the ground.</summary>
        public bool on_ground { get; set; }

        /// <summary>Where the camera is: x, y, z.</summary>
        public List<float> camera_place { get; set; } = new List<float>();

        /// <summary>The way the camera faces, as length 1: x, y, z.</summary>
        public List<float> camera_face { get; set; } = new List<float>();

        /// <summary>See <see cref="GroundLook.EdgeDistance"/>.</summary>
        public float edge_distance { get; set; }

        /// <summary>See <see cref="GroundLook.GapLength"/>.</summary>
        public float gap_length { get; set; }

        /// <summary>See <see cref="GroundLook.NextHeight"/>.</summary>
        public float next_height { get; set; }

        /// <summary>See <see cref="GroundLook.RiseDistance"/>.</summary>
        public float rise_distance { get; set; }

        /// <summary>See <see cref="GroundLook.RiseHeight"/>.</summary>
        public float rise_height { get; set; }

        /// <summary>The choices from this frame to <see cref="PlayLookShots.REACH"/> frames after it.</summary>
        public List<PlayLookChoice> ahead { get; set; } = new List<PlayLookChoice>();

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Copies the five ground numbers.</summary>
        public void SetGround(GroundLook ground) {
            edge_distance = ground.EdgeDistance;
            gap_length = ground.GapLength;
            next_height = ground.NextHeight;
            rise_distance = ground.RiseDistance;
            rise_height = ground.RiseHeight;
        }
    }

    /// <summary>
    /// A choice made after a picture.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [UnityEngine.Scripting.Preserve]
    public class PlayLookChoice {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How many frames after the picture the choice was made.</summary>
        public int frames_after { get; set; }

        /// <summary>The name of the button, from `ButtonSet.NAMES`.</summary>
        public string button { get; set; } = "";

        /// <summary>True when the button went down, false when it came up.</summary>
        public bool pressed { get; set; }
    }
}
