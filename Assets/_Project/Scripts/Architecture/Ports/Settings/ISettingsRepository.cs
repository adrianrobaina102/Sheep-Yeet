using SheepYeet.Architecture.Model;

namespace SheepYeet.Architecture.Ports.Settings
{
    public interface ISettingsRepository
    {
        UserSettings? Load();
        void Save(UserSettings settings);
    }
}
