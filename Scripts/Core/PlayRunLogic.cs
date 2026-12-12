// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Enums [noun]

    /// <summary>What the part in the scene is doing.</summary>
    public enum PlayMode {
        None,
        Record,
        Play
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// What the part in the scene does, with no Unity: it starts a play or a
    /// record, takes one step a frame, and ends with a reason. Frames before
    /// the game is ready give nothing and are not counted.
    ///
    /// See TASK-102 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class PlayRunLogic {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The player of the record being played back.</summary>
        PlayRecordPlayer? _player;

        /// <summary>The writer of the record being made.</summary>
        PlayRecordWriter? _writer;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>What is being done now.</summary>
        public PlayMode Mode { get; private set; } = PlayMode.None;

        /// <summary>The number of frames taken or given so far.</summary>
        public int Frame { get; private set; }

        /// <summary>Empty while it runs; then the reason it ended.</summary>
        public string EndReason { get; private set; } = "";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Starts to play a record back.</summary>
        /// <param name="json">The text of the record.</param>
        /// <param name="scene">The name of the scene now.</param>
        /// <param name="frame_seconds">The time of one frame now.</param>
        /// <returns>Null when it starts; else why it did not.</returns>
        public string? StartPlay(string json, string scene, double frame_seconds) {
            var check = PlayRecordReader.Read(json: json);
            if (check.Record is null) {
                return check.Errors[0];
            }
            if (check.Record.scene != scene) {
                return "refused scene: the record is of " + check.Record.scene + ", the scene now is " + scene;
            }
            if (System.Math.Abs(check.Record.frame_seconds - frame_seconds) > 1e-9) {
                return "refused frame_seconds: the record has " + check.Record.frame_seconds + ", the game now has " + frame_seconds;
            }
            _player = new PlayRecordPlayer(record: check.Record);
            _writer = null;
            Mode = PlayMode.Play;
            Frame = 0;
            EndReason = "";
            return null;
        }

        /// <summary>Starts a record.</summary>
        public void StartRecord() {
            _writer = new PlayRecordWriter();
            _player = null;
            Mode = PlayMode.Record;
            Frame = 0;
            EndReason = "";
        }

        /// <summary>Takes one step; called once a frame.</summary>
        /// <param name="ready">True once the game is ready.</param>
        /// <param name="device_held">The held value of the devices this frame.</param>
        /// <param name="held">The held value to give to the game.</param>
        /// <returns>True while it runs.</returns>
        public bool Step(bool ready, int device_held, out int held) {
            held = 0;
            if (Mode == PlayMode.None) {
                return false;
            }
            if (!ready) {
                return true;
            }
            if (Mode == PlayMode.Record) {
                held = device_held;
                _writer!.Add(held: device_held);
                Frame++;
                return true;
            }
            if (_player!.Next(held: out held)) {
                Frame++;
                return true;
            }
            Mode = PlayMode.None;
            EndReason = "file_end";
            return false;
        }

        /// <summary>Ends what is being done.</summary>
        /// <param name="scene">The name of the scene.</param>
        /// <param name="frame_seconds">The time of one frame.</param>
        /// <param name="reason">Why it ends.</param>
        /// <returns>For a record, the text of the file, or null with no frame; else null.</returns>
        public string? Stop(string scene, double frame_seconds, string reason) {
            string? text = null;
            if (Mode == PlayMode.Record && _writer is not null && Frame > 0) {
                text = _writer.ToJSON(scene: scene, frame_seconds: frame_seconds);
            }
            if (Mode != PlayMode.None) {
                EndReason = reason;
            }
            Mode = PlayMode.None;
            _player = null;
            _writer = null;
            return text;
        }
    }
}
