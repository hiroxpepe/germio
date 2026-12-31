// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.IO;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using Germio.Core;
using Germio.Model;

namespace Germio.Tests.Core {
    /// <summary>
    /// A save file is whole at any time, and one that is not does not stop the game (TASK-124).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture, NonParallelizable]
    public class SafeFileTests {
        const int SLOT = 7124;

        string _folder = "", _path = "", _new = "", _broken = "";

        [SetUp]
        public void SetUp() {
            // Storage writes to this folder when there is no Unity.
            _folder = Path.GetFullPath("StreamingAssets");
            Directory.CreateDirectory(_folder);
            _path = Path.Combine(_folder, $"snapshot_{SLOT}.json");
            _new = Path.Combine(_folder, $"snapshot_{SLOT}_new.json");
            _broken = Path.Combine(_folder, $"snapshot_{SLOT}_broken.json");
            clean();
        }

        [TearDown]
        public void TearDown() {
            clean();
        }

        [Test]
        public void Write_PutsTheWholeFileInPlace_AndLeavesNoOther() {
            SafeFile.Write(path: _path, bytes: Encoding.UTF8.GetBytes("a long first text"));
            SafeFile.Write(path: _path, bytes: Encoding.UTF8.GetBytes("two"));
            Assert.That(File.ReadAllText(_path), Is.EqualTo("two"));
            Assert.That(File.Exists(_new), Is.False);
        }

        // The old file cannot be written over here. So this is only good when the new one goes into a file of its own first.
        [Test]
        public void Write_IsFirstDoneInAFileOfItsOwn() {
            Directory.CreateDirectory(_new);
            File.WriteAllText(_path, "old");
            try {
                Assert.That(() => SafeFile.Write(path: _path, bytes: new byte[] { 1 }), Throws.InstanceOf<System.Exception>());
                Assert.That(File.ReadAllText(_path), Is.EqualTo("old"));
            } finally {
                Directory.Delete(_new);
            }
        }

        [Test]
        public void Read_TakesTheNewOne_WhenTheGameEndedBeforeItGotItsName() {
            File.WriteAllText(_new, "new");
            Assert.That(SafeFile.Exists(path: _path), Is.True);
            Assert.That(SafeFile.Read(path: _path), Is.EqualTo(Encoding.UTF8.GetBytes("new")));
            Assert.That(File.Exists(_new), Is.False);
            Assert.That(File.ReadAllText(_path), Is.EqualTo("new"));
        }

        // When the old one is still there, the new one may not be whole.
        [Test]
        public void Read_TakesTheOldOne_WhileItIsThere() {
            File.WriteAllText(_path, "old");
            File.WriteAllText(_new, "ne");
            Assert.That(SafeFile.Read(path: _path), Is.EqualTo(Encoding.UTF8.GetBytes("old")));
        }

        [TestCase("{ \"state\": { \"flags\": { \"a\""), TestCase(""), TestCase("\0\0\0\0"), TestCase("[1, 2]"), TestCase("null")]
        public async Task Snapshot_ThatCannotBeRead_IsPutAside(string text) {
            File.WriteAllText(_path, text);
            Assert.That(await Storage.LoadSnapshotAsync(slot: SLOT), Is.Null);
            Assert.That(File.Exists(_path), Is.False);
            Assert.That(File.ReadAllText(_broken), Is.EqualTo(text));
        }

        [Test]
        public async Task Snapshot_WithPartsLeftOut_HasEmptyOnes() {
            File.WriteAllText(_path, "{ \"state\": null, \"history\": null }");
            Snapshot? read = await Storage.LoadSnapshotAsync(slot: SLOT);
            Assert.That(read?.state?.flags, Is.Not.Null);
            Assert.That(read?.history?.entries, Is.Not.Null);
        }

        [Test]
        public async Task Snapshot_ComesBackAsItWasSaved() {
            var snapshot = new Snapshot();
            snapshot.state.counters["n"] = 3f;
            snapshot.history.entries.Add(new HistoryEntry { kind = "clear", target_id = "one" });
            Storage.SaveSnapshot(snapshot: snapshot, slot: SLOT);
            Storage.SaveSnapshot(snapshot: snapshot, slot: SLOT);
            Snapshot? read = await Storage.LoadSnapshotAsync(slot: SLOT);
            Assert.That(read?.state.counters["n"], Is.EqualTo(3f));
            Assert.That(read?.history.entries[0].target_id, Is.EqualTo("one"));
            await Storage.DeleteSnapshotAsync(slot: SLOT);
            Assert.That(await Storage.SnapshotExistsAsync(slot: SLOT), Is.False);
        }

        void clean() {
            foreach (string one in new[] { _path, _new, _broken }) {
                File.Delete(one);
            }
        }
    }
}
