using NUnit.Framework;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Settings;
using SheepYeet.Architecture.Ports.Settings;

namespace SheepYeet.Tests.EditMode
{
    public sealed class SaveSettingsOperationTest
    {
        [Test]
        public void Execute_SavesAndReturnsSettings_WhenSensitivityIsValid()
        {
            FakeSettingsRepository repository = new FakeSettingsRepository();
            SaveSettingsOperation operation = new SaveSettingsOperation(repository);
            UserSettings input = new UserSettings(0.35f, true);

            UserSettings result = operation.Execute(input);

            Assert.AreEqual(input, result);
            Assert.AreEqual(input, repository.SavedSettings);
        }

        [Test]
        public void Execute_ClampsSensitivityToMinimum_WhenSensitivityIsTooLow()
        {
            FakeSettingsRepository repository = new FakeSettingsRepository();
            SaveSettingsOperation operation = new SaveSettingsOperation(repository);
            UserSettings input = new UserSettings(-2f, false);

            UserSettings result = operation.Execute(input);

            Assert.AreEqual(SaveSettingsOperation.MinSensitivity, result.Sensitivity);
            Assert.AreEqual(SaveSettingsOperation.MinSensitivity, repository.SavedSettings?.Sensitivity);
        }

        private sealed class FakeSettingsRepository : ISettingsRepository
        {
            public UserSettings? SavedSettings { get; private set; }

            public UserSettings? Load() => SavedSettings;

            public void Save(UserSettings settings)
            {
                SavedSettings = settings;
            }
        }
    }
}
