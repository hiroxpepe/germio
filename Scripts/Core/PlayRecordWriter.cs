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
    /// Takes a play, one frame at a time, and gives the text of its record.
    /// Frames with the same held value, one after the other, go into one run.
    ///
    /// See TASK-101 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class PlayRecordWriter {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The held value of each run.</summary>
        readonly List<int> _held = new List<int>();

        /// <summary>The number of frames of each run.</summary>
        readonly List<int> _frames = new List<int>();

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Takes the held value of one frame.</summary>
        /// <param name="held">Bit n is the button at place n of `ButtonSet.NAMES`.</param>
        public void Add(int held) {
            int last = _held.Count - 1;
            if (last >= 0 && _held[last] == held) {
                _frames[last]++;
                return;
            }
            _held.Add(held);
            _frames.Add(1);
        }

        /// <summary>Gives the text of the record.</summary>
        /// <param name="scene">The name of the scene.</param>
        /// <param name="frame_seconds">The time of one frame, in seconds.</param>
        /// <returns>The JSON text of the file.</returns>
        public string ToJSON(string scene, double frame_seconds) {
            var runs = new JArray();
            for (int i = 0; i < _held.Count; i++) {
                var names = new JArray();
                for (int place = 0; place < ButtonSet.COUNT; place++) {
                    if ((_held[i] & (1 << place)) != 0) {
                        names.Add(ButtonSet.NAMES[place]);
                    }
                }
                runs.Add(new JObject { ["frames"] = _frames[i], ["held"] = names });
            }
            var root = new JObject {
                ["schema_version"] = 1,
                ["scene"] = scene,
                ["frame_seconds"] = frame_seconds,
                ["runs"] = runs,
            };
            return root.ToString(Formatting.Indented);
        }
    }
}
