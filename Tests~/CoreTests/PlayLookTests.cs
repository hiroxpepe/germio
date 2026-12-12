// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Collections.Generic;
using NUnit.Framework;

using Germio.Core;

namespace Germio.Tests.Core {
    /// <summary>
    /// Unit tests for <see cref="PlayLook"/>, <see cref="PlayLookShots"/>,
    /// <see cref="PlayLookReader"/> and <see cref="PlayLookWriter"/> (germio TASK-104).
    /// No Unity is needed at all.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class PlayLookTests {
#nullable enable

        const float NEAR = 0.0001f;

        static PlayLookShot makeShot() {
            return new PlayLookShot {
                frame = 40,
                picture = "level_1_a_000040.txt",
                place = new List<float> { 1f, 0.5f, 2f },
                face = new List<float> { 0f, 0f, 1f },
                speed = new List<float> { 0f, 0f, 3f },
                on_ground = true,
                camera_place = new List<float> { 1f, 3f, -4f },
                camera_face = new List<float> { 0f, -0.5f, 0.86f },
                edge_distance = 2f,
                gap_length = 1f,
                next_height = 0f,
                rise_distance = -1f,
                rise_height = 0f,
                ahead = new List<PlayLookChoice> { new PlayLookChoice { frames_after = 60, button = "y", pressed = true } },
            };
        }

        static PlayLook makeLook() {
            return new PlayLook { scene = "Level_1", frame_seconds = 1.0 / 120, shots = new List<PlayLookShot> { makeShot() } };
        }

        static string goodText() => PlayLookWriter.ToJSON(look: makeLook());

        static string firstError(string json) {
            PlayLookCheck check = PlayLookReader.Read(json: json);
            Assert.That(check.Errors.Count, Is.EqualTo(1));
            Assert.That(check.Look, Is.Null);
            return check.Errors[0];
        }

        static void sameList(List<float> got, params float[] want) {
            Assert.That(got.Count, Is.EqualTo(want.Length));
            for (int i = 0; i < want.Length; i++) {
                Assert.That(got[i], Is.EqualTo(want[i]).Within(NEAR));
            }
        }

        static List<PlayDecision> makeDecisions() {
            return new List<PlayDecision> {
                new PlayDecision(frame: 100, button: "y", pressed: true),
                new PlayDecision(frame: 130, button: "up", pressed: true),
                new PlayDecision(frame: 170, button: "y", pressed: false),
            };
        }

        [Test]
        public void Read_TextOfToJSON_GivesEveryValueBack() {
            PlayLookCheck check = PlayLookReader.Read(json: goodText());
            Assert.That(check.Errors, Is.Empty);
            PlayLook look = check.Look!;
            Assert.That(look.schema_version, Is.EqualTo(1));
            Assert.That(look.scene, Is.EqualTo("Level_1"));
            Assert.That(look.frame_seconds, Is.EqualTo(1.0 / 120).Within(1e-12));
            Assert.That(look.shots.Count, Is.EqualTo(1));
            PlayLookShot shot = look.shots[0];
            Assert.That(shot.frame, Is.EqualTo(40));
            Assert.That(shot.picture, Is.EqualTo("level_1_a_000040.txt"));
            sameList(shot.place, 1f, 0.5f, 2f);
            sameList(shot.face, 0f, 0f, 1f);
            sameList(shot.speed, 0f, 0f, 3f);
            Assert.That(shot.on_ground, Is.True);
            sameList(shot.camera_place, 1f, 3f, -4f);
            sameList(shot.camera_face, 0f, -0.5f, 0.86f);
            Assert.That(shot.edge_distance, Is.EqualTo(2f).Within(NEAR));
            Assert.That(shot.gap_length, Is.EqualTo(1f).Within(NEAR));
            Assert.That(shot.next_height, Is.EqualTo(0f).Within(NEAR));
            Assert.That(shot.rise_distance, Is.EqualTo(-1f).Within(NEAR));
            Assert.That(shot.rise_height, Is.EqualTo(0f).Within(NEAR));
            Assert.That(shot.ahead.Count, Is.EqualTo(1));
            Assert.That(shot.ahead[0].frames_after, Is.EqualTo(60));
            Assert.That(shot.ahead[0].button, Is.EqualTo("y"));
            Assert.That(shot.ahead[0].pressed, Is.True);
        }

        [Test]
        public void ToJSON_HoldsTheNamesOfTheFile() {
            string text = goodText();
            Assert.That(text, Does.Contain("\"on_ground\""));
            Assert.That(text, Does.Contain("\"edge_distance\""));
        }

        [Test]
        public void Read_NotJSON_GivesL001() {
            Assert.That(firstError(json: "not json"), Does.StartWith(PlayLookReader.NOT_JSON));
        }

        [Test]
        public void Read_SchemaVersionTwo_GivesL002() {
            Assert.That(firstError(json: goodText().Replace("\"schema_version\": 1", "\"schema_version\": 2")), Does.StartWith(PlayLookReader.WRONG_SHAPE));
        }

        [Test]
        public void Read_NoScene_GivesL003() {
            Assert.That(firstError(json: goodText().Replace("\"Level_1\"", "\"\"")), Does.StartWith(PlayLookReader.NO_SCENE));
        }

        [Test]
        public void Read_FrameSecondsZero_GivesL004() {
            PlayLook look = makeLook();
            look.frame_seconds = 0;
            Assert.That(firstError(json: PlayLookWriter.ToJSON(look: look)), Does.StartWith(PlayLookReader.NO_FRAME_TIME));
        }

        [Test]
        public void Read_NoShot_GivesL005() {
            PlayLook look = makeLook();
            look.shots.Clear();
            Assert.That(firstError(json: PlayLookWriter.ToJSON(look: look)), Does.StartWith(PlayLookReader.NO_SHOT));
        }

        [Test]
        public void Read_TwoShotsAtTheSameFrame_GivesL006AtTheSecond() {
            PlayLook look = makeLook();
            look.shots.Add(makeShot());
            Assert.That(firstError(json: PlayLookWriter.ToJSON(look: look)), Does.StartWith(PlayLookReader.FRAME_OUT_OF_ORDER + " shots[1]"));
        }

        [Test]
        public void Read_FrameBelowZero_GivesL006AtTheFirst() {
            PlayLook look = makeLook();
            look.shots[0].frame = -1;
            Assert.That(firstError(json: PlayLookWriter.ToJSON(look: look)), Does.StartWith(PlayLookReader.FRAME_OUT_OF_ORDER + " shots[0]"));
        }

        [Test]
        public void Read_PlaceOfTwoNumbers_GivesL007() {
            PlayLook look = makeLook();
            look.shots[0].place = new List<float> { 1f, 2f };
            Assert.That(firstError(json: PlayLookWriter.ToJSON(look: look)), Does.StartWith(PlayLookReader.NOT_THREE_NUMBERS + " shots[0] place"));
        }

        [Test]
        public void Read_NoPicture_GivesL008() {
            PlayLook look = makeLook();
            look.shots[0].picture = "";
            Assert.That(firstError(json: PlayLookWriter.ToJSON(look: look)), Does.StartWith(PlayLookReader.NO_PICTURE));
        }

        [Test]
        public void Read_ButtonNotInTheSet_GivesL009() {
            PlayLook look = makeLook();
            look.shots[0].ahead[0].button = "jump";
            Assert.That(firstError(json: PlayLookWriter.ToJSON(look: look)), Does.StartWith(PlayLookReader.NO_SUCH_BUTTON));
        }

        [Test]
        public void Read_NoEdgeDistance_GivesL010() {
            string text = goodText().Replace("\"edge_distance\"", "\"edge_gone\"");
            Assert.That(firstError(json: text), Does.StartWith(PlayLookReader.NO_GROUND));
        }

        [Test]
        public void Ahead_GivesTheChoicesFromTheFrameToReach() {
            List<PlayDecision> decisions = makeDecisions();
            List<PlayLookChoice> at70 = PlayLookShots.Ahead(decisions: decisions, frame: 70);
            Assert.That(at70.Count, Is.EqualTo(2));
            Assert.That((at70[0].frames_after, at70[0].button, at70[0].pressed), Is.EqualTo((30, "y", true)));
            Assert.That((at70[1].frames_after, at70[1].button, at70[1].pressed), Is.EqualTo((60, "up", true)));
            List<PlayLookChoice> at100 = PlayLookShots.Ahead(decisions: decisions, frame: 100);
            Assert.That(at100.Count, Is.EqualTo(2));
            Assert.That((at100[0].frames_after, at100[0].button, at100[0].pressed), Is.EqualTo((0, "y", true)));
            Assert.That((at100[1].frames_after, at100[1].button, at100[1].pressed), Is.EqualTo((30, "up", true)));
            Assert.That(PlayLookShots.Ahead(decisions: decisions, frame: 171), Is.Empty);
        }

        [Test]
        public void PictureName_GivesTheFrameInSixFigures() {
            Assert.That(PlayLookShots.PictureName(record: "level_1_a", frame: 40), Is.EqualTo("level_1_a_000040.txt"));
        }

        [Test]
        public void SetGround_CopiesTheFiveNumbers() {
            var shot = new PlayLookShot();
            shot.SetGround(ground: new GroundLook(edge_distance: 2f, gap_length: 1f, next_height: -0.25f, rise_distance: 1.5f, rise_height: 1f));
            Assert.That(shot.edge_distance, Is.EqualTo(2f).Within(NEAR));
            Assert.That(shot.gap_length, Is.EqualTo(1f).Within(NEAR));
            Assert.That(shot.next_height, Is.EqualTo(-0.25f).Within(NEAR));
            Assert.That(shot.rise_distance, Is.EqualTo(1.5f).Within(NEAR));
            Assert.That(shot.rise_height, Is.EqualTo(1f).Within(NEAR));
        }
    }
}
