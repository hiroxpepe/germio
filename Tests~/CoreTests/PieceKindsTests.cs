// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System;
using NUnit.Framework;
using Germio.Core;

namespace Germio.Tests.Core {
    /// <summary>
    /// The kinds of the pieces of a level, by name and by id (germio TASK-113).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class PieceKindsTests {
#nullable enable

        [TestCase("Ground_top_001", PieceKind.Ground)]
        [TestCase("Block_stone_2", PieceKind.Block)]
        [TestCase("Wall", PieceKind.Wall)]
        [TestCase("My_Block (3)", PieceKind.Block)]
        [TestCase("Ground_Block", PieceKind.Ground | PieceKind.Block)]
        [TestCase("block", PieceKind.None)]
        [TestCase("Human", PieceKind.None)]
        [TestCase("", PieceKind.None)]
        [Description("A name is read as Like() reads it: the word may be at any place in it, and the great letter counts")]
        public void Read_GoesByTheWordInTheName(string name, PieceKind want) {
            Assert.That(PieceKinds.Read(name: name), Is.EqualTo(want));
        }

        [Test, Description("A piece that was put in is found, and one that was not is told apart from one with no kind")]
        public void TryGet_KnowsWhatWasPutIn() {
            PieceKinds kinds = new();
            kinds.Add(id: -7, kind: PieceKind.Wall);
            kinds.Add(id: 8, kind: PieceKind.None);
            Assert.That(kinds.TryGet(id: -7, kind: out PieceKind wall), Is.True);
            Assert.That(wall, Is.EqualTo(PieceKind.Wall));
            Assert.That(kinds.TryGet(id: 8, kind: out PieceKind none), Is.True);
            Assert.That(none, Is.EqualTo(PieceKind.None));
            Assert.That(kinds.TryGet(id: 9, kind: out _), Is.False);
        }

        [Test, Description("The same id put in again has the new kind")]
        public void Add_Again_TakesTheNewKind() {
            PieceKinds kinds = new();
            kinds.Add(id: 1, kind: PieceKind.Wall);
            kinds.Add(id: 1, kind: PieceKind.Block);
            Assert.That(kinds.TryGet(id: 1, kind: out PieceKind kind), Is.True);
            Assert.That(kind, Is.EqualTo(PieceKind.Block));
        }

        [Test, Description("To ask for an id makes nothing in memory")]
        public void TryGet_MakesNothing() {
            PieceKinds kinds = new();
            for (int i = 0; i < 400; i++) { kinds.Add(id: i, kind: PieceKind.Block); }
            int found = find(kinds: kinds);
            long before = GC.GetAllocatedBytesForCurrentThread();
            found += find(kinds: kinds);
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
            Assert.That(found, Is.EqualTo(800));
        }

        static int find(PieceKinds kinds) {
            int found = 0;
            for (int i = 0; i < 800; i++) {
                if (kinds.TryGet(id: i, kind: out PieceKind kind) && kind == PieceKind.Block) { found++; }
            }
            return found;
        }
    }
}
