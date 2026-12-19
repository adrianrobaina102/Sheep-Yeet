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
            string grabKey = string.IsNullOrWhiteSpace(settings.GrabKey)
                ? UserSettings.DefaultGrabKey
                : settings.GrabKey.Trim().ToUpperInvariant();
            string dropThrowKey = string.IsNullOrWhiteSpace(settings.DropThrowKey)
                ? UserSettings.DefaultDropThrowKey
                : settings.DropThrowKey.Trim().ToUpperInvariant();

            UserSettings sanitized = new UserSettings(clampedSensitivity, settings.InvertY, grabKey, dropThrowKey);
            repository.Save(sanitized);
            return sanitized;
        }
    }
}
