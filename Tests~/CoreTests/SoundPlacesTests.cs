// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System;
using NUnit.Framework;

using Germio.Core;

namespace Germio.Tests.Core {
    /// <summary>
    /// A new sound does not end another one that is still there (germio TASK-120).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class SoundPlacesTests {
#nullable enable

        const int PIECE = 1, LAND = 2, JUMP = 3, CLIMB = 4;

        [TestCase(LAND)]
        [TestCase(JUMP)]
        [TestCase(CLIMB)]
        [Description("The sound of a piece goes on when the cat lands, jumps or climbs in the same moment")]
        public void Take_GivesAnotherPlace_ThanThatOfThePiece(int next) {
            var places = new SoundPlaces(count: 8, most: 2);
            int piece = places.Take(sound: PIECE, keep: true);
            int other = places.Take(sound: next, keep: false);
            Assert.That((other != piece, places.Find(sound: PIECE), places.Find(sound: next)), Is.EqualTo((true, piece, other)));
        }

        [Test, Description("A third one of the same sound takes the place of the first one")]
        public void Take_TheSameSound_TwoTimesAtMost() {
            var places = new SoundPlaces(count: 8, most: 2);
            int first = places.Take(sound: LAND, keep: false), second = places.Take(sound: LAND, keep: false);
            Assert.That((second != first, places.Take(sound: LAND, keep: false), places.Take(sound: LAND, keep: false)), Is.EqualTo((true, first, second)));
        }

        [Test, Description("With no place free, the oldest sound goes. A sound that is kept stays")]
        public void Take_WhenAllAreFull_TakesTheOldestThatIsNotKept() {
            var places = new SoundPlaces(count: 3, most: 2);
            int piece = places.Take(sound: PIECE, keep: true), land = places.Take(sound: LAND, keep: false), jump = places.Take(sound: JUMP, keep: false);
            Assert.That(places.Take(sound: CLIMB, keep: false), Is.EqualTo(land));
            Assert.That(places.Take(sound: 5, keep: true), Is.EqualTo(jump));
            Assert.That(places.Find(sound: PIECE), Is.EqualTo(piece));
        }

        [Test, Description("When all are kept, a new sound has no place")]
        public void Take_WhenAllAreKept_IsNone() {
            var places = new SoundPlaces(count: 2, most: 2);
            places.Take(sound: PIECE, keep: true);
            places.Take(sound: 5, keep: true);
            Assert.That(places.Take(sound: LAND, keep: false), Is.EqualTo(SoundPlaces.NONE));
        }

        [Test, Description("A place whose sound is over is used before the sound of another one is ended")]
        public void Free_GivesThePlaceBack() {
            var places = new SoundPlaces(count: 2, most: 2);
            int land = places.Take(sound: LAND, keep: false), jump = places.Take(sound: JUMP, keep: false);
            Assert.That(jump, Is.Not.EqualTo(land));
            places.Free(place: jump);
            Assert.That((places.Find(sound: JUMP), places.Take(sound: CLIMB, keep: false)), Is.EqualTo((SoundPlaces.NONE, jump)));
        }

        [Test, Description("The newest of two is found")]
        public void Find_GivesTheNewest() {
            var places = new SoundPlaces(count: 4, most: 2);
            places.Take(sound: LAND, keep: false);
            int second = places.Take(sound: LAND, keep: false);
            Assert.That(places.Find(sound: LAND), Is.EqualTo(second));
        }

        [Test, Description("No new memory is taken in ten thousand plays")]
        public void Take_TakesNoMemory() {
            var places = new SoundPlaces(count: 8, most: 2);
            play(places: places, times: 100);
            long before = GC.GetAllocatedBytesForCurrentThread();
            int last = play(places: places, times: 10000);
            long after = GC.GetAllocatedBytesForCurrentThread();
            Assert.That((after - before, last >= 0 && last != places.Find(sound: PIECE)), Is.EqualTo((0L, true)));
        }

        static int play(SoundPlaces places, int times) {
            int last = places.Take(sound: PIECE, keep: true);
            for (int i = 0; i < times; i++) {
                last = places.Take(sound: LAND + i % 12, keep: false);
                if (i % 5 == 0) {
                    places.Free(place: last);
                    last = places.Take(sound: LAND, keep: false);
                }
            }
            return last;
        }
    }
}
