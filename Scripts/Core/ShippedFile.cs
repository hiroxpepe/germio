// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.IO;
using System.Threading.Tasks;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Reads a file that ships with a game. On a PC such a file is in a folder. On an Android phone it is
    /// inside the package of the app: <c>File</c> does not see it, and nothing may be written there.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class ShippedFile {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>
        /// Comes after the scheme of an address, such as <c>jar:file://</c> on Android. A path of the disk never has it.
        /// </summary>
        const string SCHEME_MARK = "://";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Properties [noun, adjective]

        /// <summary>
        /// Reads a file inside the package by its address, and gives null when there is none. A test puts another one here.
        /// </summary>
        public static Func<string, Task<byte[]?>> ReadPackage { get; set; } = DefaultReader;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// True when the folder is inside the package of the app, and no folder of the disk.
        /// </summary>
        public static bool IsInPackage(string folder) {
            return folder.Contains(SCHEME_MARK);
        }

        /// <summary>
        /// The folder for what a game writes while it runs: the one that ships with the game when it is on the
        /// disk, and the one that the app has for itself when it is not.
        /// </summary>
        public static string FolderToWrite(string shipped, string own) {
            return IsInPackage(folder: shipped) ? own : shipped;
        }

        /// <summary>
        /// Reads all of a file, and gives null when there is none. Call it from the main thread of Unity.
        /// </summary>
        public static async Task<byte[]?> ReadAsync(string folder, string name) {
            if (IsInPackage(folder: folder)) {
                return await ReadPackage(arg: folder.TrimEnd('/') + "/" + name);
            }
            string path = Path.Combine(folder, name);
            return File.Exists(path) ? await File.ReadAllBytesAsync(path) : null;
        }

        /// <summary>
        /// The reader of a real game. The request of Unity is the one way into the package of an app.
        /// </summary>
        public static async Task<byte[]?> DefaultReader(string address) {
#if UNITY_5_3_OR_NEWER
            using var request = UnityEngine.Networking.UnityWebRequest.Get(uri: address);
            var going = request.SendWebRequest();
            while (!going.isDone) { await Task.Yield(); }
            return request.result == UnityEngine.Networking.UnityWebRequest.Result.Success ? request.downloadHandler.data : null;
#else
            await Task.Yield();
            throw new NotSupportedException(message: $"Only Unity reads out of a package: {address}");
#endif
        }
    }
}
