// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Says in which frame the name of the pad has to be read (germio TASK-113). A read of the names
    /// makes an array, so it is not done in each frame. It is made once, and makes nothing after that.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class PadNameWatch {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The frames from one read to the next, while a pad is there and has no name.</summary>
        public const int FRAMES = 30;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>True after the first frame.</summary>
        bool _begun;

        /// <summary>True when a pad was there in the frame before.</summary>
        bool _present;

        /// <summary>The frames since the last read.</summary>
        int _frames;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>True when the last read gave a name.</summary>
        public bool Named { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Called in each frame. It gives true when the names have to be read now.</summary>
        /// <param name="present">True when a pad is there.</param>
        /// <param name="changed">True when it is another pad than in the frame before.</param>
        public bool Asks(bool present, bool changed) {
            bool news = !_begun || changed || present != _present;
            _begun = true;
            _present = present;
            _frames++;
            // With no pad the name has no part in what is picked, so only news is read.
            return news || (present && !Named && _frames >= FRAMES);
        }

        /// <summary>Takes what was read.</summary>
        /// <param name="named">True when the first name is not empty.</param>
        public void Take(bool named) {
            Named = named;
            _frames = 0;
        }
    }
}
