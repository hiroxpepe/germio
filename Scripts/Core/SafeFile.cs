// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.IO;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Writes a file so that a whole one is on the disk at any time, also when the game or the phone goes off in the middle.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class SafeFile {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>
        /// What the name of a file has at its end while it is written, and when it could not be read.
        /// </summary>
        const string NEW = "_new", BROKEN = "_broken";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Writes all of a file. The old one goes only when the new one is whole.
        /// </summary>
        /// <param name="path">Its path.</param>
        /// <param name="bytes">All that is in it.</param>
        public static void Write(string path, byte[] bytes) {
            string made = named(path: path, end: NEW);
            using (var file = new FileStream(made, FileMode.Create, FileAccess.Write)) {
                file.Write(bytes, 0, bytes.Length);
                // Out of the memory of the phone, and onto its disk.
                file.Flush(flushToDisk: true);
            }
            File.Delete(path);
            File.Move(made, path);
        }

        /// <summary>
        /// Reads all of a file, and gives null when there is none.
        /// </summary>
        /// <param name="path">Its path.</param>
        public static byte[]? Read(string path) {
            string made = named(path: path, end: NEW);
            // With no old one, the new one is whole: the old one goes only after that.
            if (!File.Exists(path) && File.Exists(made)) {
                File.Move(made, path);
            }
            return File.Exists(path) ? File.ReadAllBytes(path) : null;
        }

        /// <summary>
        /// True when the file is there, or a whole new one that has not got its name.
        /// </summary>
        /// <param name="path">Its path.</param>
        public static bool Exists(string path) {
            return File.Exists(path) || File.Exists(named(path: path, end: NEW));
        }

        /// <summary>
        /// Gives a file that cannot be read another name, so that it is not in the way, and can be looked at.
        /// </summary>
        /// <param name="path">Its path.</param>
        public static void PutAside(string path) {
            string aside = named(path: path, end: BROKEN);
            File.Delete(aside);
            File.Move(path, aside);
        }

        /// <summary>
        /// Takes a file away, with a new one that has not got its name.
        /// </summary>
        /// <param name="path">Its path.</param>
        public static void Delete(string path) {
            File.Delete(path);
            File.Delete(named(path: path, end: NEW));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>
        /// Gives the path of a file with something more at the end of its name.
        /// </summary>
        static string named(string path, string end) {
            return Path.Combine(Path.GetDirectoryName(path) ?? string.Empty, Path.GetFileNameWithoutExtension(path) + end + Path.GetExtension(path));
        }
    }
}
