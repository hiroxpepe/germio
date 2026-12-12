// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// What reading a record gave back: the record, only when there is no
    /// error, and the errors, each one starting with its mark.
    ///
    /// See TASK-101 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class PlayRecordCheck {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the result of one reading.</summary>
        /// <param name="record">The record, or null.</param>
        /// <param name="errors">The errors.</param>
        public PlayRecordCheck(PlayRecord? record, IReadOnlyList<string> errors) {
            Record = record;
            Errors = errors;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The record, or null when there is an error.</summary>
        public PlayRecord? Record { get; }

        /// <summary>The errors; empty when the record is good.</summary>
        public IReadOnlyList<string> Errors { get; }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Reads the text of a record and checks it. The first error found, in
    /// the order of the marks, is the one given back.
    ///
    /// See TASK-101 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class PlayRecordReader {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>P001: the text is not JSON, or not a JSON object.</summary>
        public const string NOT_JSON = "P001";

        /// <summary>P002: the shape of the file is not 1.</summary>
        public const string WRONG_SHAPE = "P002";

        /// <summary>P003: the scene is not there, or is empty.</summary>
        public const string NO_SCENE = "P003";

        /// <summary>P004: the time of one frame is not there, or is 0 or less.</summary>
        public const string NO_FRAME_TIME = "P004";

        /// <summary>P005: there is no run.</summary>
        public const string NO_RUN = "P005";

        /// <summary>P006: a run takes less than 1 frame.</summary>
        public const string RUN_TOO_SHORT = "P006";

        /// <summary>P007: a run holds a name that is not a button.</summary>
        public const string NO_SUCH_BUTTON = "P007";

        /// <summary>P008: a run holds one name two times.</summary>
        public const string BUTTON_TWO_TIMES = "P008";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Reads the text of a record, and checks it.</summary>
        /// <param name="json">The text of the file.</param>
        /// <returns>The record and the errors.</returns>
        public static PlayRecordCheck Read(string json) {
            JObject root;
            try {
                if (JToken.Parse(json) is not JObject parsed) {
                    return fail(error: NOT_JSON + " the text is not a JSON object");
                }
                root = parsed;
            } catch (JsonException) {
                return fail(error: NOT_JSON + " the text is not JSON");
            }
            if (root["schema_version"] is not JValue version || version.Type != JTokenType.Integer || (long) version != 1) {
                return fail(error: WRONG_SHAPE + " schema_version must be 1");
            }
            if (root["scene"] is not JValue scene || scene.Type != JTokenType.String || string.IsNullOrEmpty((string?) scene)) {
                return fail(error: NO_SCENE + " scene must be a name");
            }
            if (root["frame_seconds"] is not JValue seconds || (seconds.Type != JTokenType.Float && seconds.Type != JTokenType.Integer) || (double) seconds <= 0) {
                return fail(error: NO_FRAME_TIME + " frame_seconds must be over 0");
            }
            if (root["runs"] is not JArray runs || runs.Count == 0) {
                return fail(error: NO_RUN + " runs must hold one run or more");
            }
            var record = new PlayRecord {
                schema_version = 1,
                scene = (string) scene!,
                frame_seconds = (double) seconds,
            };
            for (int i = 0; i < runs.Count; i++) {
                string at = "runs[" + i + "]";
                if (runs[i] is not JObject run || run["frames"] is not JValue frames || frames.Type != JTokenType.Integer || (long) frames < 1) {
                    return fail(error: RUN_TOO_SHORT + " " + at + " must take 1 frame or more");
                }
                var held = new List<string>();
                if (run["held"] is JArray names) {
                    foreach (JToken one in names) {
                        string name = one.Type == JTokenType.String ? (string) one! : one.ToString();
                        if (ButtonSet.IndexOf(name: name) < 0) {
                            return fail(error: NO_SUCH_BUTTON + " " + at + " holds " + name + ", which is not a button");
                        }
                        if (held.Contains(name)) {
                            return fail(error: BUTTON_TWO_TIMES + " " + at + " holds " + name + " two times");
                        }
                        held.Add(name);
                    }
                }
                record.runs.Add(new PlayRun { frames = (int) (long) frames, held = held });
            }
            return new PlayRecordCheck(record: record, errors: new List<string>());
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>Gives back a result with one error and no record.</summary>
        static PlayRecordCheck fail(string error) {
            return new PlayRecordCheck(record: null, errors: new List<string> { error });
        }
    }
}
