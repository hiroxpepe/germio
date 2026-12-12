// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// What <see cref="PlayLookReader.Read"/> found: the look, or why not.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class PlayLookCheck {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the result of a read.</summary>
        public PlayLookCheck(PlayLook? look, IReadOnlyList<string> errors) {
            Look = look;
            Errors = errors;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The look, when there is no error.</summary>
        public PlayLook? Look { get; }

        /// <summary>None, or the first error, starting with its mark.</summary>
        public IReadOnlyList<string> Errors { get; }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Reads and checks the text of a look file.
    ///
    /// See TASK-104 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class PlayLookReader {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The text is not a JSON object.</summary>
        public const string NOT_JSON = "L001";

        /// <summary>schema_version is not 1.</summary>
        public const string WRONG_SHAPE = "L002";

        /// <summary>scene is not a name.</summary>
        public const string NO_SCENE = "L003";

        /// <summary>frame_seconds is not over 0.</summary>
        public const string NO_FRAME_TIME = "L004";

        /// <summary>shots is not there, or holds no shot.</summary>
        public const string NO_SHOT = "L005";

        /// <summary>A frame is less than 0, or not more than the one before.</summary>
        public const string FRAME_OUT_OF_ORDER = "L006";

        /// <summary>A list of a place or a way is not three numbers.</summary>
        public const string NOT_THREE_NUMBERS = "L007";

        /// <summary>picture is not a name.</summary>
        public const string NO_PICTURE = "L008";

        /// <summary>A button of ahead is not a button.</summary>
        public const string NO_SUCH_BUTTON = "L009";

        /// <summary>on_ground, a ground number, or frames_after is not right.</summary>
        public const string NO_GROUND = "L010";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        /// <summary>The names of the lists of three numbers, in the order they are checked.</summary>
        static readonly string[] THREE_NUMBERS = { "place", "face", "speed", "camera_place", "camera_face" };

        /// <summary>The names of the five ground numbers.</summary>
        static readonly string[] GROUND_NUMBERS = { "edge_distance", "gap_length", "next_height", "rise_distance", "rise_height" };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Reads the text and checks it.</summary>
        public static PlayLookCheck Read(string json) {
            JObject root;
            try {
                if (JToken.Parse(json) is not JObject parsed) {
                    return fail(error: NOT_JSON + " the text is not a JSON object");
                }
                root = parsed;
            } catch (JsonException) {
                return fail(error: NOT_JSON + " the text is not JSON");
            }
            if (root["schema_version"] is not JValue version || version.Type != JTokenType.Integer || (long) version != 1) {
                return fail(error: WRONG_SHAPE + " schema_version must be 1");
            }
            if (root["scene"] is not JValue scene || scene.Type != JTokenType.String || string.IsNullOrEmpty((string?) scene)) {
                return fail(error: NO_SCENE + " scene must be a name");
            }
            if (!isNumber(token: root["frame_seconds"]) || (double) root["frame_seconds"]! <= 0) {
                return fail(error: NO_FRAME_TIME + " frame_seconds must be over 0");
            }
            if (root["shots"] is not JArray shots || shots.Count == 0) {
                return fail(error: NO_SHOT + " shots must hold one shot or more");
            }
            var look = new PlayLook {
                schema_version = 1,
                scene = (string) scene!,
                frame_seconds = (double) root["frame_seconds"]!,
            };
            int before = -1;
            for (int i = 0; i < shots.Count; i++) {
                string at = "shots[" + i + "]";
                if (shots[i] is not JObject one || one["frame"] is not JValue frame || frame.Type != JTokenType.Integer || (long) frame < 0 || (long) frame <= before) {
                    return fail(error: FRAME_OUT_OF_ORDER + " " + at + " frame must be 0 or more, and more than the one before");
                }
                before = (int) (long) frame;
                if (one["picture"] is not JValue picture || picture.Type != JTokenType.String || string.IsNullOrEmpty((string?) picture)) {
                    return fail(error: NO_PICTURE + " " + at + " picture must be a name");
                }
                var shot = new PlayLookShot { frame = before, picture = (string) picture! };
                foreach (string name in THREE_NUMBERS) {
                    List<float>? numbers = threeNumbers(token: one[name]);
                    if (numbers is null) {
                        return fail(error: NOT_THREE_NUMBERS + " " + at + " " + name + " must be three numbers");
                    }
                    setList(shot: shot, name: name, numbers: numbers);
                }
                if (one["on_ground"] is not JValue ground || ground.Type != JTokenType.Boolean) {
                    return fail(error: NO_GROUND + " " + at + " on_ground must be true or false");
                }
                shot.on_ground = (bool) ground;
                foreach (string name in GROUND_NUMBERS) {
                    if (!isNumber(token: one[name])) {
                        return fail(error: NO_GROUND + " " + at + " " + name + " must be a number");
                    }
                }
                shot.edge_distance = (float) one["edge_distance"]!;
                shot.gap_length = (float) one["gap_length"]!;
                shot.next_height = (float) one["next_height"]!;
                shot.rise_distance = (float) one["rise_distance"]!;
                shot.rise_height = (float) one["rise_height"]!;
                if (one["ahead"] is JArray ahead) {
                    for (int j = 0; j < ahead.Count; j++) {
                        string where = at + " ahead[" + j + "]";
                        if (ahead[j] is not JObject choice || choice["button"] is not JValue button || button.Type != JTokenType.String || ButtonSet.IndexOf(name: (string) button!) < 0) {
                            return fail(error: NO_SUCH_BUTTON + " " + where + " button must be a name of a button");
                        }
                        if (choice["frames_after"] is not JValue after || after.Type != JTokenType.Integer || (long) after < 0) {
                            return fail(error: NO_GROUND + " " + where + " frames_after must be a whole number of 0 or more");
                        }
                        if (choice["pressed"] is not JValue pressed || pressed.Type != JTokenType.Boolean) {
                            return fail(error: NO_GROUND + " " + where + " pressed must be true or false");
                        }
                        shot.ahead.Add(new PlayLookChoice { frames_after = (int) (long) after, button = (string) button!, pressed = (bool) pressed });
                    }
                }
                look.shots.Add(shot);
            }
            return new PlayLookCheck(look: look, errors: new List<string>());
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>A result with one error and no look.</summary>
        static PlayLookCheck fail(string error) {
            return new PlayLookCheck(look: null, errors: new List<string> { error });
        }

        /// <summary>True when the token is a number.</summary>
        static bool isNumber(JToken? token) {
            return token is JValue value && (value.Type == JTokenType.Float || value.Type == JTokenType.Integer);
        }

        /// <summary>The three numbers of the token, or null when it is not three numbers.</summary>
        static List<float>? threeNumbers(JToken? token) {
            if (token is not JArray array || array.Count != 3) {
                return null;
            }
            var numbers = new List<float>(3);
            foreach (JToken one in array) {
                if (!isNumber(token: one)) {
                    return null;
                }
                numbers.Add((float) one);
            }
            return numbers;
        }

        /// <summary>Puts the numbers in the list of the given name.</summary>
        static void setList(PlayLookShot shot, string name, List<float> numbers) {
            switch (name) {
                case "place": shot.place = numbers; break;
                case "face": shot.face = numbers; break;
                case "speed": shot.speed = numbers; break;
                case "camera_place": shot.camera_place = numbers; break;
                default: shot.camera_face = numbers; break;
            }
        }
    }
}
