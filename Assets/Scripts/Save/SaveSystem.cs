using System;
using System.IO;
using UnityEngine;

namespace CyberStrike.Save
{
    /// <summary>
    /// JSON file-based save system. Writes to
    /// <c>Application.persistentDataPath/save.json</c> so it survives app
    /// reinstalls/updates on Android. Swap for PlayerPrefs or an encrypted
    /// binary writer later if needed.
    /// </summary>
    public static class SaveSystem
    {
        private const string FileName = "save.json";
        private static SaveData _cached;

        private static string FilePath =>
            Path.Combine(Application.persistentDataPath, FileName);

        public static SaveData Current
        {
            get
            {
                if (_cached == null) Load();
                return _cached;
            }
        }

        public static void Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    var json = File.ReadAllText(FilePath);
                    _cached = JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
                }
                else
                {
                    _cached = new SaveData();
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveSystem] Load failed: {e}. Starting fresh.");
                _cached = new SaveData();
            }
        }

        public static void Save()
        {
            if (_cached == null) return;
            try
            {
                var json = JsonUtility.ToJson(_cached, prettyPrint: false);
                File.WriteAllText(FilePath, json);
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveSystem] Save failed: {e}");
            }
        }

        public static void ResetToDefaults()
        {
            _cached = new SaveData();
            Save();
        }
    }
}
