using System;
using System.IO;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Ports.Settings;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Settings
{
    public sealed class JsonSettingsRepository : ISettingsRepository
    {
        private readonly string filePath;

        public JsonSettingsRepository(string fileName = "settings.json")
        {
            filePath = Path.Combine(Application.persistentDataPath, fileName);
        }

        public UserSettings? Load()
        {
            if (!File.Exists(filePath))
                return null;

            try
            {
                string json = File.ReadAllText(filePath);
                if (string.IsNullOrWhiteSpace(json))
                    return null;

                SettingsDto dto = JsonUtility.FromJson<SettingsDto>(json);
                float volume = dto.hasMasterVolume ? dto.masterVolume : UserSettings.DefaultMasterVolume;
                return new UserSettings(dto.sensitivity, dto.invertY, dto.grabKey, dto.dropThrowKey, dto.attackKey, dto.minimalHud, volume);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Failed to load settings from '{filePath}': {ex.Message}");
                return null;
            }
        }

        public void Save(UserSettings settings)
        {
            try
            {
                SettingsDto dto = new SettingsDto
                {
                    sensitivity = settings.Sensitivity,
                    invertY = settings.InvertY,
                    grabKey = settings.GrabKey,
                    dropThrowKey = settings.DropThrowKey,
                    attackKey = settings.AttackKey,
                    minimalHud = settings.MinimalHud,
                    masterVolume = settings.MasterVolume,
                    hasMasterVolume = true
                };

                string json = JsonUtility.ToJson(dto, true);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Failed to save settings to '{filePath}': {ex.Message}");
            }
        }

        [Serializable]
        private struct SettingsDto
        {
            public float sensitivity;
            public bool invertY;
            public string grabKey;
            public string dropThrowKey;
            public string attackKey;
            public bool minimalHud;
            public float masterVolume;
            public bool hasMasterVolume;
            public bool invertY;
            public string grabKey;
            public string dropThrowKey;
            public string attackKey;
            public bool minimalHud;
        }
    }
}
