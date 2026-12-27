using NUnit.Framework;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Operations.Settings;
using SheepYeet.Architecture.Ports.Settings;

namespace SheepYeet.Tests.EditMode
{
    public sealed class LoadSettingsOperationTest
    {
        [Test]
        public void Execute_ReturnsDefaults_WhenRepositoryHasNoSavedSettings()
        {
            FakeSettingsRepository repository = new FakeSettingsRepository(null);
            LoadSettingsOperation operation = new LoadSettingsOperation(repository);
            UserSettings defaults = new UserSettings(0.15f, false);

            UserSettings result = operation.Execute(defaults);

            Assert.AreEqual(defaults, result);
        }

        [Test]
        public void Execute_ReturnsSavedSettings_WhenRepositoryHasData()
        {
            UserSettings saved = new UserSettings(0.42f, true, "F", "G", "Mouse1");
            FakeSettingsRepository repository = new FakeSettingsRepository(saved);
            LoadSettingsOperation operation = new LoadSettingsOperation(repository);
            UserSettings defaults = new UserSettings(0.15f, false);

            UserSettings result = operation.Execute(defaults);

            Assert.AreEqual(saved, result);
        }

        private sealed class FakeSettingsRepository : ISettingsRepository
        {
            private readonly UserSettings? stored;

            public FakeSettingsRepository(UserSettings? stored)
            {
                this.stored = stored;
            }

            public UserSettings? Load() => stored;
            public void Save(UserSettings settings) { }
        }
    }
}
