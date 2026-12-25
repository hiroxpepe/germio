// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Says if a body that is shifted by force has room for it (germio TASK-116).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class ShiftRoom {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How deep a body may be in a thing that it only touches.</summary>
        public const float TOUCH = 0.02f;

        /// <summary>How far a body goes at one time. It is less than any wall is thick.</summary>
        public const float SHORT = 0.03f;

        /// <summary>How many short shifts one long one has at most.</summary>
        public const int MOST_TURNS = 32;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Says if a short shift may be done.</summary>
        /// <param name="before">How deep the body is in the thing now.</param>
        /// <param name="after">How deep it would be.</param>
        public static bool Allows(float before, float after) {
            return after <= TOUCH || after <= before;
        }

        /// <summary>Says into how many short shifts a long one is cut.</summary>
        /// <param name="far">How far the body is to go.</param>
        public static int Turns(float far) {
            if (!(far > 0f)) { return 0; }
            float turns = far / SHORT;
            int whole = turns >= MOST_TURNS ? MOST_TURNS : (int) turns;
            return whole < MOST_TURNS && turns - whole > 0.001f ? whole + 1 : whole;
        }
    }
}
