using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Ports.Settings;

namespace SheepYeet.Architecture.Operations.Settings
{
    public sealed class LoadSettingsOperation
    {
        private readonly ISettingsRepository repository;

        public LoadSettingsOperation(ISettingsRepository repository)
        {
            this.repository = repository;
        }

        public UserSettings Execute(UserSettings defaults)
        {
            UserSettings? loaded = repository.Load();
            if (!loaded.HasValue)
                return defaults;

            UserSettings value = loaded.Value;
            string grabKey = string.IsNullOrWhiteSpace(value.GrabKey) ? defaults.GrabKey : value.GrabKey;
            string dropThrowKey = string.IsNullOrWhiteSpace(value.DropThrowKey) ? defaults.DropThrowKey : value.DropThrowKey;
            string attackKey = string.IsNullOrWhiteSpace(value.AttackKey) ? defaults.AttackKey : value.AttackKey;

            return new UserSettings(
                value.Sensitivity,
                value.InvertY,
                grabKey,
                dropThrowKey,
                attackKey,
                value.MinimalHud,
                value.MasterVolume);
        }
    }
}
