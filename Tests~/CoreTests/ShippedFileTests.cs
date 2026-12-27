// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

using Germio.Core;

namespace Germio.Tests.Core {
    /// <summary>
    /// Holds the read of the files that ship with a game to a phone too, where they are inside the package
    /// of the app and not in a folder (germio TASK-118).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class ShippedFileTests {
#nullable enable

        const string ANDROID = "jar:file:///data/app/com.example.game/base.apk!/assets";

        static readonly string SYSTEM = Path.GetFullPath(
            Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../Scripts/Systems/GameSystem.cs"));

        readonly List<string> _asked = new();

        [TearDown]
        public void TearDown() {
            ShippedFile.ReadPackage = ShippedFile.DefaultReader;
            _asked.Clear();
        }

        [TestCase(ANDROID, true)]
        [TestCase("https://example.com/game/StreamingAssets", true)]
        [TestCase("C:/Users/a/game/Assets/StreamingAssets", false)]
        [TestCase("/home/a/game/StreamingAssets", false)]
        [TestCase("StreamingAssets", false)]
        [TestCase("", false)]
        [Description("A folder with a scheme before it is no folder of the disk")]
        public void IsInPackage_GoesByTheScheme(string folder, bool expected) {
            Assert.That(ShippedFile.IsInPackage(folder: folder), Is.EqualTo(expected));
        }

        [Test, Description("A phone keeps the state of the play in the folder that the app may write to, and a PC where it did before")]
        public void FolderToWrite_IsNeverInThePackage() {
            Assert.That(ShippedFile.FolderToWrite(shipped: ANDROID, own: "/data/own"), Is.EqualTo("/data/own"));
            Assert.That(ShippedFile.FolderToWrite(shipped: "C:/game/StreamingAssets", own: "C:/own"), Is.EqualTo("C:/game/StreamingAssets"));
        }

        [Test, Description("The scenario is read out of the package, by the whole address of the file")]
        public async Task LoadAsync_ReadsOutOfThePackage() {
            ship(name: "germio.json", text: "{\"schema_version\":1,\"root\":{\"id\":\"home\"}}", with_mark: false);
            var loaded = await Storage.LoadAsync(base_path: ANDROID);
            Assert.That(loaded, Is.Not.Null);
            Assert.That(loaded!.root.id, Is.EqualTo("home"));
            Assert.That(_asked, Is.EqualTo(new[] { ANDROID + "/germio.json" }));
        }

        [Test, Description("The mark that some editors put at the start of a text does not stop the read")]
        public async Task LoadAsync_ReadsATextWithAMark() {
            ship(name: "germio.json", text: "{\"root\":{\"id\":\"home\"}}", with_mark: true);
            var loaded = await Storage.LoadAsync(base_path: ANDROID);
            Assert.That(loaded!.root.id, Is.EqualTo("home"));
        }

        [Test, Description("A package without a scenario gives null, after both names were asked for")]
        public async Task LoadAsync_GivesNullWhenThePackageHasNone() {
            ship(name: "other.json", text: "{}", with_mark: false);
            Assert.That(await Storage.LoadAsync(base_path: ANDROID), Is.Null);
            Assert.That(_asked, Is.EqualTo(new[] { ANDROID + "/germio.json", ANDROID + "/germio.dat" }));
        }

        [Test, Description("The store says if a scenario was there, so that a game does not go on with no rules and no word")]
        public async Task Store_SaysIfItWasLoaded() {
            ship(name: "germio.json", text: "{\"root\":{\"id\":\"home\"}}", with_mark: false);
            var store = new Store(scenario: new Germio.Model.Scenario());
            Assert.That(store.IsLoaded, Is.False);
            await store.InitializeAsync(base_path: ANDROID);
            Assert.That(store.IsLoaded, Is.True);
            ship(name: "other.json", text: "{}", with_mark: false);
            await store.InitializeAsync(base_path: ANDROID);
            Assert.That(store.IsLoaded, Is.False);
        }

        [Test, Description("The error is told in a game that is sold too, where GermioLog writes nothing")]
        public void GameSystem_TellsTheError() {
            string text = File.ReadAllText(path: SYSTEM);
            Assert.That(text.Contains("_store.IsLoaded"), Is.True);
            Assert.That(text.Contains("Debug.LogError("), Is.True);
        }

        /// <summary>
        /// Puts one file in a package that is not there.
        /// </summary>
        void ship(string name, string text, bool with_mark) {
            var encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: with_mark);
            byte[] bytes = [.. encoding.GetPreamble(), .. encoding.GetBytes(s: text)];
            ShippedFile.ReadPackage = path => {
                _asked.Add(item: path);
                return Task.FromResult<byte[]?>(result: path == ANDROID + "/" + name ? bytes : null);
            };
        }
    }
}
