// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using Germio.Model;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The values of a State that a game keeps from scene to scene. A name is a group and a key, such as "counters.coin".
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class KeptValues {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        /// <summary>
        /// The names of numbers that were cut already.
        /// </summary>
        static readonly Dictionary<string, (bool IsCounter, string Key)> NUMBERS = new Dictionary<string, (bool IsCounter, string Key)>();

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Cuts a name into its group and its key.
        /// </summary>
        /// <param name="name">Such as "counters.coin".</param>
        /// <param name="group">"flags", "counters", "inventory" or "persistence".</param>
        /// <param name="key">The key in that group.</param>
        /// <returns>False when it is not a name of a value.</returns>
        public static bool Read(string? name, out string group, out string key) {
            int at = name == null ? -1 : name.IndexOf(value: '.');
            group = at < 0 ? string.Empty : name!.Substring(startIndex: 0, length: at);
            key = at < 0 ? string.Empty : name!.Substring(startIndex: at + 1);
            return key.Length > 0 && key.IndexOf(value: '.') < 0 && (group is "flags" or "counters" or "inventory" or "persistence");
        }

        /// <summary>
        /// Copies the values with these names from one State to another.
        /// </summary>
        /// <param name="names">The names. A name that is not right is left out.</param>
        /// <param name="from">Where they are read.</param>
        /// <param name="to">Where they are put.</param>
        /// <param name="is_full">True when a value that is not there is put as false, 0 or no text. So a file has all the names, and one that it does not have is new in the game.</param>
        public static void Copy(List<string> names, State from, State to, bool is_full) {
            foreach (string name in names) {
                if (!Read(name: name, group: out string group, key: out string key)) { continue; }
                switch (group) {
                    case "flags":     copyOne(from: from.flags, to: to.flags, key: key, none: false, is_full: is_full); break;
                    case "counters":  copyOne(from: from.counters, to: to.counters, key: key, none: 0f, is_full: is_full); break;
                    case "inventory": copyOne(from: from.inventory, to: to.inventory, key: key, none: 0, is_full: is_full); break;
                    default:          copyOne(from: from.persistence, to: to.persistence, key: key, none: string.Empty, is_full: is_full); break;
                }
            }
        }

        /// <summary>
        /// Gives the number that has this name, such as "counters.time". Its name is cut only the first time, so that a rule makes no memory in play.
        /// </summary>
        /// <param name="name">A name of a counter, or of a thing in the inventory.</param>
        /// <param name="state">Where it is read.</param>
        /// <returns>0 when there is no such number.</returns>
        public static float NumberOf(string name, State state) {
            ReadAhead(name: name);
            (bool is_counter, string key) = NUMBERS[name];
            if (is_counter) { return state.counters.TryGetValue(key, out float number) ? number : 0f; }
            return state.inventory.TryGetValue(key, out int amount) ? amount : 0f;
        }

        /// <summary>
        /// Cuts the name of a number before it is needed.
        /// </summary>
        /// <param name="name">The name.</param>
        public static void ReadAhead(string name) {
            if (NUMBERS.ContainsKey(key: name)) { return; }
            bool is_right = Read(name: name, group: out string group, key: out string key) && group is "counters" or "inventory";
            NUMBERS[name] = (group == "counters", is_right ? key : string.Empty);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>
        /// Copies one value.
        /// </summary>
        static void copyOne<T>(Map<string, T> from, Map<string, T> to, string key, T none, bool is_full) {
            if (from.TryGetValue(key, out T value)) {
                to[key] = value;
            } else if (is_full) {
                to[key] = none;
            }
        }
    }
}
