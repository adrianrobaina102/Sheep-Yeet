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
            return repository.Load() ?? defaults;
        }
    }
}
