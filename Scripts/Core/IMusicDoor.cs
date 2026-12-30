// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Interfaces

    /// <summary>
    /// The one door of a game to its music. Each song has a name, and so has each order that the game gives to the music while a song goes on. All
    /// of it is called from the thread of the game, and comes back at once.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public interface IMusicDoor {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Asks for a song to be made ready, so that it begins at once when it is played.
        /// </summary>
        /// <param name="name">The name of the song. One that is not known is an error.</param>
        public void Load(string name);

        /// <summary>
        /// Plays a song from its start in place of the one of now. The one of now goes on till the new one is ready. All orders end.
        /// </summary>
        /// <param name="name">The name of the song. One that is not known is an error.</param>
        public void Play(string name);

        /// <summary>
        /// Begins an order. It may be said in each frame.
        /// </summary>
        /// <param name="order">The name of the order. One that is not known is an error.</param>
        public void Begin(string order);

        /// <summary>
        /// Ends an order. It may be said in each frame.
        /// </summary>
        /// <param name="order">The name of the order. One that is not known is an error.</param>
        public void End(string order);

        /// <summary>
        /// Makes all music as loud as this. It stays so when another song comes.
        /// </summary>
        /// <param name="volume">How loud it is, from 0 to 1.</param>
        /// <param name="seconds">How long it takes to get there.</param>
        public void Fade(float volume, float seconds);
    }
}
