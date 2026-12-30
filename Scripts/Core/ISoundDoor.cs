// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Interfaces

    /// <summary>
    /// The one door of a game to its sounds. Each sound has a name, and each play has a number. What is behind it can be files or a sound that is
    /// made at that moment, and the game does not know which. All of it is called from the thread of the game.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public interface ISoundDoor {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Plays a sound, and gives the number of the play, or 0 when it is not heard.
        /// </summary>
        /// <param name="name">The name of the sound. One that is not known is an error.</param>
        /// <param name="volume">How many times its own level it is, from 0 to 4.</param>
        /// <param name="pitch">How much higher it is, in half tones, from -24 to 24.</param>
        /// <param name="pan">Where it comes from: -1 is left, and 1 is right.</param>
        public int Play(string name, float volume = 1f, float pitch = 0f, float pan = 0f);

        /// <summary>
        /// Changes a play that goes on. With one that is over, nothing is done.
        /// </summary>
        /// <param name="play">The number of the play.</param>
        /// <param name="volume">How many times its own level it is, from 0 to 4.</param>
        /// <param name="pitch">How much higher it is, in half tones, from -24 to 24.</param>
        /// <param name="pan">Where it comes from: -1 is left, and 1 is right.</param>
        public void Move(int play, float volume = 1f, float pitch = 0f, float pan = 0f);

        /// <summary>
        /// Stops a play. With one that is over, nothing is done.
        /// </summary>
        /// <param name="play">The number of the play.</param>
        public void Stop(int play);

        /// <summary>
        /// Holds all sounds of a group.
        /// </summary>
        /// <param name="group">The name of the group.</param>
        public void Hold(string group);

        /// <summary>
        /// Lets the sounds of a group go on from where they were held.
        /// </summary>
        /// <param name="group">The name of the group.</param>
        public void Release(string group);

        /// <summary>
        /// Stops all sounds of a group.
        /// </summary>
        /// <param name="group">The name of the group.</param>
        public void StopAll(string group);
    }
}
