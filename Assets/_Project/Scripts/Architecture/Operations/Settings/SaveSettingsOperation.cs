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
            UserSettings sanitized = new UserSettings(clampedSensitivity, settings.InvertY);

            repository.Save(sanitized);
            return sanitized;
        }
    }
}
