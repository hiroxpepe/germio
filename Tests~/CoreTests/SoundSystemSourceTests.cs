// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace Germio.Tests.Core {
    /// <summary>
    /// Reads the text of what plays the sounds, since it is made of parts of Unity (germio TASK-120).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class SoundSystemSourceTests {
        static readonly string FOLDER = Path.GetFullPath(path: Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../Scripts/Systems"));

        [Test, Description("The sounds have no one source that they all go through")]
        public void SoundSystem_PlaysThroughThePlaces() {
            string text = read(name: "SoundSystem.cs");
            Assert.That(text, Does.Not.Contain("_audio_source_se1"));
            Assert.That(text, Does.Contain("AddComponent<SoundPlayer>()"));
        }

        [Test, Description("The sound of a piece is kept")]
        public void SoundSystem_KeepsThePiece() {
            Assert.That(Regex.IsMatch(input: read(name: "SoundSystem.cs"), pattern: @"_se_item_clip,[^;]*keep: true"), Is.True);
        }

        [Test, Description("What goes on stands still in a pause, and ends when the level is done")]
        public void SoundSystem_StopsWhatGoesOn() {
            string text = read(name: "SoundSystem.cs");
            Assert.That(text, Does.Contain(".Paused += _player.Pause"));
            Assert.That(text, Does.Contain(".Resumed += _player.GoOn"));
            Assert.That(Regex.IsMatch(input: text, pattern: @"case MusicClip\.BeatLevel:[^}]*EndLoops\(\)"), Is.True);
        }

        [Test, Description("All sources are made at the start, and none in a play")]
        public void SoundPlayer_MakesNothingInAPlay() {
            string text = read(name: "SoundPlayer.cs");
            string start = text.Substring(startIndex: text.IndexOf(value: "void Awake()"));
            string rest = text.Substring(startIndex: 0, length: text.IndexOf(value: "void Awake()"));
            Assert.That(Regex.Matches(input: rest, pattern: @"AddComponent|new \w+[\[(]|\$""").Count, Is.EqualTo(Regex.Matches(input: rest, pattern: @"readonly [^;]*new").Count));
            Assert.That(start, Does.Contain("AddComponent<AudioSource>()"));
        }

        [Test, Description("A sound that goes on may be softer, higher, and with no end")]
        public void SoundPlayer_KeepsASoundAsItIsAskedFor() {
            string text = read(name: "SoundPlayer.cs");
            Assert.That(text, Does.Contain("public void Keep(int place, AudioClip? clip, float volume = 1f, float pitch = 1f, bool round = false)"));
            Assert.That(text, Does.Contain("loop.volume = volume;"));
            Assert.That(text, Does.Contain("loop.pitch = pitch;"));
            Assert.That(text, Does.Contain("loop.loop = round;"));
            Assert.That(text, Does.Contain("LOOPS = 8"));
        }

        [Test, Description("A game may have its own sounds in place of these")]
        public void SoundSystem_LetsAGameTakeOver() {
            string text = read(name: "SoundSystem.cs");
            Assert.That(text, Does.Contain("public Action<SfxClip>? Instead { get; set; }"));
            Assert.That(Regex.IsMatch(input: text, pattern: @"public void Play\(SfxClip type\) \{\s*if \(Instead != null\) \{\s*Instead\(type\);\s*return;"), Is.True);
            Assert.That(Regex.IsMatch(input: text, pattern: @"public void StopSfxClip\(\) \{\s*if \(Instead == null\)"), Is.True);
        }

        static string read(string name) {
            string path = Path.Combine(FOLDER, name);
            return File.Exists(path: path) ? File.ReadAllText(path: path) : string.Empty;
        }
    }
}
