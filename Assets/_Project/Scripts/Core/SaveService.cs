using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace FermGame.Core
{
    public static class SaveService
    {
        public const string FileName = "fermgame_save.json";
        public const int CurrentVersion = 1;

        public static string DefaultPath => Path.Combine(Application.persistentDataPath, FileName);

        public static SaveData LoadOrCreate()
        {
            var data = LoadFromPath(DefaultPath);
            if (data != null) return data;

            data = new SaveData
            {
                DeviceId = Guid.NewGuid().ToString("N"),
                CreatedUtcMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                LastSeenUtcMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };
            data.Inventory.Add(new ItemStack { ItemId = ItemIds.Wheat, Count = 5 });
            data.Inventory.Add(new ItemStack { ItemId = ItemIds.Corn, Count = 3 });
            data.Inventory.Add(new ItemStack { ItemId = ItemIds.Carrot, Count = 2 });
            data.Inventory.Add(new ItemStack { ItemId = ItemIds.Feed, Count = 2 });
            SaveToPath(data, DefaultPath);
            return data;
        }

        public static SaveData LoadFromPath(string path)
        {
            if (!File.Exists(path)) return null;

            try
            {
                string json = File.ReadAllText(path, Encoding.UTF8);
                var data = JsonUtility.FromJson<SaveData>(json);
                if (data == null) return TryBackup(path);
                if (!VerifyChecksum(data)) return TryBackup(path);
                if (data.Version > CurrentVersion) return TryBackup(path);
                Migrate(data);
                return data;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Save load failed: " + exception.Message);
                return TryBackup(path);
            }
        }

        private static SaveData TryBackup(string path)
        {
            string backup = path + ".bak";
            if (!File.Exists(backup)) return null;

            try
            {
                string json = File.ReadAllText(backup, Encoding.UTF8);
                var data = JsonUtility.FromJson<SaveData>(json);
                if (data == null) return null;
                Migrate(data);
                Debug.LogWarning("Loaded backup save.");
                return data;
            }
            catch (Exception exception)
            {
                Debug.LogError("Backup load failed: " + exception.Message);
                return null;
            }
        }

        public static void Save(SaveData data)
        {
            SaveToPath(data, DefaultPath);
        }

        public static void SaveToPath(SaveData data, string path)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));

            data.Version = CurrentVersion;
            data.LastSeenUtcMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            data.Checksum = ComputeChecksum(data);

            string directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

            string json = JsonUtility.ToJson(data, true);
            string temp = path + ".tmp";
            File.WriteAllText(temp, json, Encoding.UTF8);

            if (File.Exists(path))
            {
                string backup = path + ".bak";
                try
                {
                    File.Copy(path, backup, true);
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("Backup failed: " + exception.Message);
                }
            }

            if (File.Exists(path)) File.Delete(path);
            File.Move(temp, path);
        }

        public static bool VerifyChecksum(SaveData data)
        {
            if (string.IsNullOrEmpty(data.Checksum)) return false;
            string expected = data.Checksum;
            string actual = ComputeChecksum(data);
            return string.Equals(expected, actual, StringComparison.Ordinal);
        }

        private static string ComputeChecksum(SaveData data)
        {
            string original = data.Checksum;
            data.Checksum = string.Empty;
            string json = JsonUtility.ToJson(data);
            data.Checksum = original;

            using (var sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(json));
                var builder = new StringBuilder(hash.Length * 2);
                foreach (byte value in hash) builder.Append(value.ToString("x2"));
                return builder.ToString();
            }
        }

        private static void Migrate(SaveData data)
        {
            if (data.Version < 1) data.Version = 1;
        }

        public static void Delete()
        {
            if (File.Exists(DefaultPath)) File.Delete(DefaultPath);
            if (File.Exists(DefaultPath + ".bak")) File.Delete(DefaultPath + ".bak");
        }
    }
}
