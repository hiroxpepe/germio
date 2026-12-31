// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using Germio.Model;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Provides serialization and deserialization for game save data.
    /// Supports both plain JSON (for development) and AES-encrypted binary (for production).
    /// All file I/O is async to avoid blocking the main thread on Android storage.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class Storage {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const string SCENARIO_PATH = "germio.json";
        const string SCENARIO_ENC_PATH = "germio.dat";
        const string SNAPSHOT_PATH_TEMPLATE = "snapshot_{0}.json";
        const string SNAPSHOT_ENC_PATH_TEMPLATE = "snapshot_{0}.dat";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        static readonly JsonSerializerSettings SETTINGS = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            Converters = { new StringEnumConverter() }
        };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Asynchronously loads game save data from file.
        /// Tries to load plain JSON first, then encrypted binary if not found.
        /// </summary>
        /// <returns>Deserialized <see cref="Scenario"/> object, or null if not found.</returns>
        public static async Task<Scenario?> LoadAsync(string? base_path = null) {
            string dir        = base_path ?? Directory.GetCurrentDirectory();
            byte[]? plain     = await ShippedFile.ReadAsync(folder: dir, name: SCENARIO_PATH);
            if (plain != null) {
                return toScenario(json: toText(bytes: plain));
            }
            byte[]? enc = await ShippedFile.ReadAsync(folder: dir, name: SCENARIO_ENC_PATH);
            if (enc != null) {
                var (key, iv) = Vault.GetKey();
                return toScenario(json: await decryptAesAsync(data: enc, key: key, iv: iv));
            }
            return null;
        }

        /// <summary>
        /// Asynchronously saves game data to file.
        /// Writes as plain JSON in development, or as encrypted binary in production.
        /// </summary>
        /// <param name="data">The <see cref="Scenario"/> object to serialize and save.</param>
        /// <param name="encrypt">If true, saves as encrypted binary; otherwise, saves as plain JSON.</param>
        public static async Task SaveAsync(Scenario data, bool encrypt = false, string? base_path = null) {
            string dir        = base_path ?? Directory.GetCurrentDirectory();
            string path_json  = Path.Combine(dir, SCENARIO_PATH);
            string path_enc   = Path.Combine(dir, SCENARIO_ENC_PATH);
            string json       = JsonConvert.SerializeObject(data, SETTINGS);
            if (encrypt) {
                var (key, iv) = Vault.GetKey();
                byte[] enc    = await encryptAesAsync(plain_text: json, key: key, iv: iv);
                await File.WriteAllBytesAsync(path_enc, enc);
            }
            else {
                await File.WriteAllTextAsync(path_json, json, Encoding.UTF8);
            }
        }

        /// <summary>
        /// Asynchronously loads a runtime snapshot from the specified slot.
        /// Tries plaintext snapshot_N.json first, then encrypted snapshot_N.dat.
        /// </summary>
        public static async Task<Snapshot?> LoadSnapshotAsync(int slot) {
            string plain_path = string.Format(SNAPSHOT_PATH_TEMPLATE, slot);
            string enc_path = string.Format(SNAPSHOT_ENC_PATH_TEMPLATE, slot);
            string base_dir = getSnapshotFolder();
            string plain_full = Path.Combine(base_dir, plain_path);
            string enc_full = Path.Combine(base_dir, enc_path);

            return await readSnapshotAsync(path: plain_full, is_encrypted: false) ?? await readSnapshotAsync(path: enc_full, is_encrypted: true);
        }

        /// <summary>
        /// Asynchronously saves a runtime snapshot to the specified slot.
        /// Writes plaintext in development; encrypted in production.
        /// </summary>
        public static async Task SaveSnapshotAsync(Snapshot snapshot, int slot) {
            string base_dir = getSnapshotFolder();
            string text = JsonConvert.SerializeObject(value: snapshot, settings: SETTINGS);
#if UNITY_EDITOR || DEBUG
            string plain_path = string.Format(SNAPSHOT_PATH_TEMPLATE, slot);
            string plain_full = Path.Combine(base_dir, plain_path);
            await Task.Run(() => SafeFile.Write(path: plain_full, bytes: Encoding.UTF8.GetBytes(text)));
#else
            string enc_path = string.Format(SNAPSHOT_ENC_PATH_TEMPLATE, slot);
            string enc_full = Path.Combine(base_dir, enc_path);
            byte[] enc_bytes = await encryptAesAsync(plain_text: text, key: Vault.GetKey().key, iv: Vault.GetKey().iv);
            await Task.Run(() => SafeFile.Write(path: enc_full, bytes: enc_bytes));
#endif
        }

        /// <summary>
        /// Synchronously saves a runtime snapshot to the specified slot.
        /// Writes plaintext only (no encryption). Used by SceneLoader.handleTransition
        /// to guarantee the snapshot file is fully written before SceneManager.LoadScene
        /// triggers the new scene's GameSystem to read it. (Phase 5.8 v2 fix6 hotfix7)
        ///
        /// The async variant is fire-and-forget by callers, which races with the new
        /// scene's LoadSnapshotAsync — that race causes current_node to revert to the
        /// initial value from germio.json. The sync variant prevents this.
        /// </summary>
        public static void SaveSnapshot(Snapshot snapshot, int slot) {
            string base_dir = getSnapshotFolder();
            string text = JsonConvert.SerializeObject(value: snapshot, settings: SETTINGS);
            string plain_path = string.Format(SNAPSHOT_PATH_TEMPLATE, slot);
            string plain_full = Path.Combine(base_dir, plain_path);
            SafeFile.Write(path: plain_full, bytes: Encoding.UTF8.GetBytes(text));
        }

        /// <summary>
        /// Returns true if a snapshot exists for the specified slot (plaintext or encrypted).
        /// </summary>
        public static Task<bool> SnapshotExistsAsync(int slot) {
            string base_dir = getSnapshotFolder();
            string plain_full = Path.Combine(base_dir, string.Format(SNAPSHOT_PATH_TEMPLATE, slot));
            string enc_full = Path.Combine(base_dir, string.Format(SNAPSHOT_ENC_PATH_TEMPLATE, slot));
            bool exists = SafeFile.Exists(path: plain_full) || SafeFile.Exists(path: enc_full);
            return Task.FromResult(exists);
        }

        /// <summary>
        /// Deletes the snapshot at the specified slot (both plaintext and encrypted, if present).
        /// </summary>
        public static Task DeleteSnapshotAsync(int slot) {
            string base_dir = getSnapshotFolder();
            string plain_full = Path.Combine(base_dir, string.Format(SNAPSHOT_PATH_TEMPLATE, slot));
            string enc_full = Path.Combine(base_dir, string.Format(SNAPSHOT_ENC_PATH_TEMPLATE, slot));
            SafeFile.Delete(path: plain_full);
            SafeFile.Delete(path: enc_full);
            return Task.CompletedTask;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>
        /// Gets the folder of the snapshots. On a phone it is the one that the app may write to, since the files
        /// that ship with the game are inside its package there.
        /// </summary>
        static string getSnapshotFolder() {
#if UNITY_5_3_OR_NEWER
            return ShippedFile.FolderToWrite(shipped: UnityEngine.Application.streamingAssetsPath, own: UnityEngine.Application.persistentDataPath);
#else
            return "StreamingAssets";
#endif
        }

        /// <summary>
        /// Reads a snapshot from a file, and gives null when there is none. A file that cannot be read is put aside, so that the game begins.
        /// </summary>
        static async Task<Snapshot?> readSnapshotAsync(string path, bool is_encrypted) {
            byte[]? bytes = SafeFile.Read(path: path);
            if (bytes == null) { return null; }
            try {
                string text = is_encrypted
                    ? await decryptAesAsync(data: bytes, key: Vault.GetKey().key, iv: Vault.GetKey().iv)
                    : toText(bytes: bytes);
                Snapshot? read = JsonConvert.DeserializeObject<Snapshot>(value: text, settings: SETTINGS);
                if (read != null) {
                    read.state   ??= new State();
                    read.history ??= new History();
                    return read;
                }
            } catch (Exception fault) when (fault is JsonException or CryptographicException) {
                Germio.GermioLog.Write(message: $"[Germio Storage] the snapshot could not be read: {fault.Message}");
            }
            SafeFile.PutAside(path: path);
            return null;
        }

        /// <summary>
        /// Reads bytes as a text, with or without the mark that some editors put at its start.
        /// </summary>
        static string toText(byte[] bytes) {
            using var reader = new StreamReader(stream: new MemoryStream(buffer: bytes), encoding: Encoding.UTF8);
            return reader.ReadToEnd();
        }

        /// <summary>
        /// Makes the scenario out of its JSON.
        /// </summary>
        static Scenario toScenario(string json) {
            return JObject.Parse(json).ToObject<Scenario>(JsonSerializer.Create(SETTINGS))!;
        }

        /// <summary>
        /// Asynchronously decrypts AES-encrypted binary data to a JSON string.
        /// </summary>
        static async Task<string> decryptAesAsync(byte[] data, byte[] key, byte[] iv)        {
            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            using var ms = new MemoryStream(data);
            using var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
            using var sr = new StreamReader(cs, Encoding.UTF8);
            return await sr.ReadToEndAsync();
        }

        /// <summary>
        /// Asynchronously encrypts a JSON string to AES-encrypted binary data.
        /// </summary>
        static async Task<byte[]> encryptAesAsync(string plain_text, byte[] key, byte[] iv) {
            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            using var ms = new MemoryStream();
            await using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
            await using (var sw = new StreamWriter(cs, Encoding.UTF8)) {
                await sw.WriteAsync(plain_text);
            }
            return ms.ToArray();
        }
    }
}