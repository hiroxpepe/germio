// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

using Germio.Core;

namespace Germio.Tests.Core {
    /// <summary>
    /// The numbers of the plays behind the door of the sounds, and the text of the door to files.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class SoundPlaysTests {
        const int STEP = 1, PIECE = 2, WIND = 3;

        [Test, Description("The number of a play that is over is not that of the one that came into its place")]
        public void Take_NeverGivesTheSameNumberAgain() {
            var plays = new SoundPlays(shots: 1, rounds: 1, most: 1);
            int first = plays.Take(sound: STEP, keep: false, round: false), second = plays.Take(sound: STEP, keep: false, round: false);
            Assert.That((first != 0, second != first), Is.EqualTo((true, true)));
            Assert.That((plays.PlaceOf(play: first), plays.PlaceOf(play: second)), Is.EqualTo((SoundPlaces.NONE, 0)));
        }

        [Test, Description("A sound that goes on has a place of its own, that no short sound takes")]
        public void Take_KeepsWhatGoesOnApart() {
            var plays = new SoundPlays(shots: 2, rounds: 2, most: 2);
            int wind = plays.Take(sound: WIND, keep: false, round: true);
            for (int i = 0; i < 9; i++) { plays.Take(sound: 10 + i, keep: false, round: false); }
            Assert.That(plays.PlaceOf(play: wind), Is.EqualTo(2));
        }

        [Test, Description("When all are kept, a new sound is 0, and 0 is in no place")]
        public void Take_WhenAllAreKept_IsNothing() {
            var plays = new SoundPlays(shots: 1, rounds: 1, most: 2);
            int piece = plays.Take(sound: PIECE, keep: true, round: false);
            Assert.That(plays.Take(sound: STEP, keep: false, round: false), Is.EqualTo(0));
            Assert.That((plays.PlaceOf(play: 0), plays.PlaceOf(play: piece)), Is.EqualTo((SoundPlaces.NONE, 0)));
        }

        [Test, Description("A place that is free has no play, and is given again")]
        public void Free_GivesBothKindsOfPlacesBack() {
            var plays = new SoundPlays(shots: 1, rounds: 1, most: 1);
            int step = plays.Take(sound: STEP, keep: true, round: false), wind = plays.Take(sound: WIND, keep: true, round: true);
            Assert.That((plays.IsTaken(place: 0), plays.IsTaken(place: 1)), Is.EqualTo((true, true)));
            plays.Free(place: 0);
            plays.Free(place: 1);
            Assert.That((plays.IsTaken(place: 0), plays.IsTaken(place: 1), plays.PlaceOf(play: step), plays.PlaceOf(play: wind)), Is.EqualTo((false, false, SoundPlaces.NONE, SoundPlaces.NONE)));
            Assert.That(plays.Take(sound: PIECE, keep: false, round: false), Is.Not.EqualTo(0));
        }

        [Test, Description("A play takes no new memory")]
        public void Take_MakesNothing() {
            var plays = new SoundPlays(shots: 8, rounds: 8, most: 2);
            void step(int turn) {
                int play = plays.Take(sound: turn % 20, keep: false, round: turn % 5 == 0);
                if (turn % 3 == 0) { plays.Free(place: plays.PlaceOf(play: play)); }
            }
            for (int i = 0; i < 100; i++) { step(turn: i); }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 2000; i++) { step(turn: i); }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        [Test, Description("A sound that is held is not over, and all sources are made at the start")]
        public void ClipSounds_HoldsAndMakesNothing() {
            string text = File.ReadAllText(path: Path.GetFullPath(path: Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../Scripts/Systems/ClipSounds.cs")));
            Assert.That(text, Does.Contain("class ClipSounds : MonoBehaviour, ISoundDoor"));
            Assert.That(Regex.IsMatch(input: text, pattern: @"void clean\(\)[^}]*!_sources\[i\]\.isPlaying && !_held\.Contains"), Is.True);
            Assert.That(Regex.Matches(input: text, pattern: "AddComponent").Count, Is.EqualTo(1));
        }
    }
}
