// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Gives the text of a look file.
    ///
    /// See TASK-104 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class PlayLookWriter {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The text of <paramref name="look"/>, one value to a line.</summary>
        public static string ToJSON(PlayLook look) {
            return JObject.FromObject(look).ToString(Formatting.Indented);
        }
    }
}
