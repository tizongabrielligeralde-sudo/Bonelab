using System;
using System.IO;
using UnityEngine;
using UnityEngine.XR;

namespace VRHandGame
{
    /// <summary>Loads/saves settings.json in persistentDataPath and applies display settings.</summary>
    public static class SettingsManager
    {
        static GameSettings current;
        public static event Action Changed;

        public static GameSettings Current
        {
            get { if (current == null) Load(); return current; }
        }

        static string FilePath => Path.Combine(Application.persistentDataPath, "settings.json");

        public static void Load()
        {
            try
            {
                if (File.Exists(FilePath))
                    current = JsonUtility.FromJson<GameSettings>(File.ReadAllText(FilePath));
            }
            catch (Exception e) { Debug.LogWarning("Settings load failed: " + e.Message); }
            if (current == null) current = new GameSettings();
            ApplyDisplay();
        }

        public static void Save()
        {
            try { File.WriteAllText(FilePath, JsonUtility.ToJson(current, true)); }
            catch (Exception e) { Debug.LogWarning("Settings save failed: " + e.Message); }
        }

        /// <summary>Call after changing a value. Pass save=true to also write to disk.</summary>
        public static void NotifyChanged(bool save = false)
        {
            ApplyDisplay();
            Changed?.Invoke();
            if (save) Save();
        }

        public static void ResetToDefaults()
        {
            current = new GameSettings();
            NotifyChanged(true);
        }

        static void ApplyDisplay()
        {
            var s = current;
            Application.targetFrameRate = s.targetFps;
            QualitySettings.SetQualityLevel(Mathf.Clamp(s.qualityLevel, 0, QualitySettings.names.Length - 1), true);
            XRSettings.eyeTextureResolutionScale = s.renderScale;
        }
    }
}
