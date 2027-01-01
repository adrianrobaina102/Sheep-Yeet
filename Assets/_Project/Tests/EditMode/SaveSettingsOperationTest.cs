using NUnit.Framework;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Settings;
using SheepYeet.Architecture.Ports.Settings;

namespace SheepYeet.Tests.EditMode
{
    public sealed class SaveSettingsOperationTest
    {
        [Test]
        public void Execute_SavesAndReturnsSettings_WhenSettingsAreValid()
        {
            FakeSettingsRepository repository = new FakeSettingsRepository();
            SaveSettingsOperation operation = new SaveSettingsOperation(repository);
            UserSettings input = new UserSettings(0.35f, true, "F", "G", "Mouse1", minimalHud: true, masterVolume: 0.7f);

            UserSettings result = operation.Execute(input);

            Assert.AreEqual(input, result);
            Assert.AreEqual(input, repository.SavedSettings);
            Assert.IsTrue(result.MinimalHud);
            Assert.AreEqual(0.7f, result.MasterVolume, 0.001f);
        }

        [Test]
        public void Execute_ClampsSensitivityToMinimum_WhenSensitivityIsTooLow()
        {
            FakeSettingsRepository repository = new FakeSettingsRepository();
            SaveSettingsOperation operation = new SaveSettingsOperation(repository);
            UserSettings input = new UserSettings(-2f, false, "e", "q", " r ");

            UserSettings result = operation.Execute(input);

            Assert.AreEqual(SaveSettingsOperation.MinSensitivity, result.Sensitivity);
            Assert.AreEqual("E", result.GrabKey);
            Assert.AreEqual("Q", result.DropThrowKey);
            Assert.AreEqual("R", result.AttackKey);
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
