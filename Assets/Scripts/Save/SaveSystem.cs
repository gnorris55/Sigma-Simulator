using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SigmaSimulator
{
    /// <summary>One save file on disk and what it contains.</summary>
    public class SaveFile
    {
        public string Path;
        public SaveData Data;
    }

    /// <summary>
    /// Writes and reads save files, and moves between the main menu and the game.
    /// Every save is a new JSON file in <see cref="Folder"/>, so earlier saves stay loadable.
    /// </summary>
    public static class SaveSystem
    {
        public const string MenuScene = "MainMenu";
        public const string GameScene = "SampleScene";

        public static string Folder => System.IO.Path.Combine(Application.persistentDataPath, "Saves");

        /// <summary>The save to apply when the game scene starts; null for a new game.</summary>
        static SaveData pendingLoad;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => pendingLoad = null;

        public static string Save(SaveData data)
        {
            Directory.CreateDirectory(Folder);
            var now = DateTime.Now;
            data.savedAt = now.ToString("o", CultureInfo.InvariantCulture);
            string path = System.IO.Path.Combine(Folder, "save_" + now.ToString("yyyyMMdd_HHmmss_fff", CultureInfo.InvariantCulture) + ".json");
            File.WriteAllText(path, JsonUtility.ToJson(data, true));
            return path;
        }

        /// <summary>All readable saves, newest first. Unreadable files are skipped.</summary>
        public static List<SaveFile> List()
        {
            var saves = new List<SaveFile>();
            if (!Directory.Exists(Folder)) return saves;
            foreach (var path in Directory.GetFiles(Folder, "*.json"))
            {
                try
                {
                    var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
                    if (data != null) saves.Add(new SaveFile { Path = path, Data = data });
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"Skipping unreadable save {path}: {e.Message}");
                }
            }
            saves.Sort((a, b) => b.Data.SavedAtTime.CompareTo(a.Data.SavedAtTime));
            return saves;
        }

        public static void StartNewGame()
        {
            pendingLoad = null;
            SceneManager.LoadScene(GameScene);
        }

        public static void LoadGame(SaveData data)
        {
            pendingLoad = data;
            SceneManager.LoadScene(string.IsNullOrEmpty(data.scene) ? GameScene : data.scene);
        }

        /// <summary>Go to another scene, carrying the current game state (not written to disk).</summary>
        public static void Travel(SaveData carried, string scene)
        {
            pendingLoad = carried;
            SceneManager.LoadScene(scene);
        }

        /// <summary>Returns the save waiting to be applied (if any) and clears it.</summary>
        public static SaveData TakePendingLoad()
        {
            var data = pendingLoad;
            pendingLoad = null;
            return data;
        }

        public static string Describe(SaveData data) =>
            data.SavedAtTime.ToString("ddd d MMM yyyy, HH:mm:ss", CultureInfo.CurrentCulture);
    }
}
