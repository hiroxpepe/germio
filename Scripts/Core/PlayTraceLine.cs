// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Globalization;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The trace of a play by the master (TASK-110): the first line of the file, and one line
    /// of a frame, with the parts kept apart by a tab. No Unity.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class PlayTraceLine {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The mark between two parts of a line.</summary>
        const string TAB = "\t";

        /// <summary>The form of a number: 3 places after the point.</summary>
        const string NUMBER = "0.000";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The first line of the file: the names of the parts of a line.</summary>
        public const string HEAD = "frame\ttime\theld\tx\ty\tz\tway\tspeed_x\tspeed_y\tspeed_z\tgrounded\tclimbing\tpushing\tfacing\tunder\tcamera_way";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>One line of a frame.</summary>
        public static string Of(int frame, double time, int held, float x, float y, float z, float way, float speed_x, float speed_y, float speed_z, bool grounded, bool climbing, bool pushing, bool facing, string under, float camera_way) {
            return frame.ToString(provider: CultureInfo.InvariantCulture) + TAB + time.ToString(format: NUMBER, provider: CultureInfo.InvariantCulture) + TAB + ButtonSet.NamesOf(held: held)
                + TAB + number(value: x) + TAB + number(value: y) + TAB + number(value: z) + TAB + number(value: way)
                + TAB + number(value: speed_x) + TAB + number(value: speed_y) + TAB + number(value: speed_z)
                + TAB + bit(on: grounded) + TAB + bit(on: climbing) + TAB + bit(on: pushing) + TAB + bit(on: facing)
                + TAB + under + TAB + number(value: camera_way);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>A number with 3 places after the point.</summary>
        static string number(float value) {
            return value.ToString(format: NUMBER, provider: CultureInfo.InvariantCulture);
        }

        /// <summary>1 or 0.</summary>
        static string bit(bool on) {
            return on ? "1" : "0";
        }
    }
}
