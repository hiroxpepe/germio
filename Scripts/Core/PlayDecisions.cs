// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>One moment of choice: a button goes down or comes up.</summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class PlayDecision {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes one moment of choice.</summary>
        /// <param name="frame">The frame it comes at.</param>
        /// <param name="button">The name of the button.</param>
        /// <param name="pressed">True when it goes down, false when it comes up.</param>
        public PlayDecision(int frame, string button, bool pressed) {
            Frame = frame;
            Button = button;
            Pressed = pressed;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The frame it comes at.</summary>
        public int Frame { get; }

        /// <summary>The name of the button.</summary>
        public string Button { get; }

        /// <summary>True when it goes down, false when it comes up.</summary>
        public bool Pressed { get; }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Finds the moments of choice in a record.
    ///
    /// See TASK-102 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class PlayDecisions {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Finds the moments of choice, in the order of frame, then of ButtonSet.NAMES.</summary>
        /// <param name="record">A record with no error.</param>
        /// <returns>The moments of choice.</returns>
        public static List<PlayDecision> Find(PlayRecord record) {
            var found = new List<PlayDecision>();
            int before = 0;
            int frame = 0;
            foreach (PlayRun run in record.runs) {
                int held = 0;
                foreach (string name in run.held) {
                    held |= 1 << ButtonSet.IndexOf(name: name);
                }
                int changed = held ^ before;
                for (int place = 0; place < ButtonSet.COUNT; place++) {
                    int bit = 1 << place;
                    if ((changed & bit) != 0) {
                        found.Add(new PlayDecision(frame: frame, button: ButtonSet.NAMES[place], pressed: (held & bit) != 0));
                    }
                }
                before = held;
                frame += run.frames;
            }
            return found;
        }
    }
}
