// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Enums [noun]

    /// <summary>What a piece of a level is, by its name. It may be more than one.</summary>
    [Flags]
    public enum PieceKind {
        /// <summary>None of them.</summary>
        None = 0,
        /// <summary>A ground.</summary>
        Ground = 1,
        /// <summary>A block.</summary>
        Block = 2,
        /// <summary>A wall.</summary>
        Wall = 4,
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The kinds of the pieces by their ids (germio TASK-113). A read of a name makes a text, so each
    /// name is read one time, and the id is asked for after that.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class PieceKinds {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The kinds by id.</summary>
        readonly Dictionary<int, PieceKind> _kinds = new();

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Says what a name stands for.</summary>
        /// <param name="name">The name of the object.</param>
        public static PieceKind Read(string name) {
            PieceKind kind = PieceKind.None;
            if (name.Contains(value: Env.GROUND_TYPE)) { kind |= PieceKind.Ground; }
            if (name.Contains(value: Env.BLOCK_TYPE)) { kind |= PieceKind.Block; }
            if (name.Contains(value: Env.WALL_TYPE)) { kind |= PieceKind.Wall; }
            return kind;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Puts in the kind of a piece.</summary>
        /// <param name="id">The id of the object.</param>
        /// <param name="kind">The kind.</param>
        public void Add(int id, PieceKind kind) {
            _kinds[id] = kind;
        }

        /// <summary>Gives the kind of a piece. It gives false when it was not put in.</summary>
        /// <param name="id">The id of the object.</param>
        /// <param name="kind">The kind.</param>
        public bool TryGet(int id, out PieceKind kind) {
            return _kinds.TryGetValue(key: id, value: out kind);
        }
    }
}
