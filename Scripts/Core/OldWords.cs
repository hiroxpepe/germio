// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The words of single games that Germio still sends by itself, because games that are there use them.
    /// Nothing new comes in here. A new game gives its own words in its scenes and in its germio.json. When the last of the old games has done so too, this file goes.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class OldWords {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The flag of GameSystem.Home.</summary>
        public const string HOME_FLAG = "player_at_home";

        /// <summary>The flag of GameSystem.Beat.</summary>
        public const string BEAT_FLAG = "is_beat";

        /// <summary>The signal of Home, when its scene gives no other.</summary>
        public const string HOME_SIGNAL = "vol_home";

        /// <summary>The notify that NoticeSystem has a text for, when its scene gives no other.</summary>
        public const string CLEAR_NOTICE = "level_clear";
    }
}
