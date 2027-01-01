using System;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Ports.Settings;

namespace SheepYeet.Architecture.Operations.Settings
{
    public sealed class SaveSettingsOperation
    {
        public const float MinSensitivity = 0.01f;

        private readonly ISettingsRepository repository;

        public SaveSettingsOperation(ISettingsRepository repository)
        {
            this.repository = repository;
        }

        public UserSettings Execute(UserSettings settings)
        {
            float clampedSensitivity = Math.Max(MinSensitivity, settings.Sensitivity);
            float clampedVolume = Math.Clamp(settings.MasterVolume, 0f, 1f);
            string grabKey = SanitizeKey(settings.GrabKey, UserSettings.DefaultGrabKey);
            string dropThrowKey = SanitizeKey(settings.DropThrowKey, UserSettings.DefaultDropThrowKey);
            string attackKey = SanitizeKey(settings.AttackKey, UserSettings.DefaultAttackKey);

            UserSettings sanitized = new UserSettings(clampedSensitivity, settings.InvertY, grabKey, dropThrowKey, attackKey, settings.MinimalHud, clampedVolume);
            repository.Save(sanitized);
            return sanitized;
        }

        private static string SanitizeKey(string key, string fallback)
            => string.IsNullOrWhiteSpace(key) ? fallback : key.Trim().ToUpperInvariant();
    }
}
