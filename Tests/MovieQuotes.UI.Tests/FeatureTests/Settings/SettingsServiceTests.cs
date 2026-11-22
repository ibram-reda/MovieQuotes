namespace MovieQuotes.UI.Tests.FeatureTests.Settings;

using MovieQuotes.UI.Models;
using MovieQuotes.UI.Services;
using System;
using System.IO;
using System.Threading.Tasks;
using Xunit;

public class SettingsServiceTests
{
    [Fact]
    public void MissingSettingsAreNotConfigured()
    {
        var directory = CreateTemporaryDirectory();
        try
        {
            var service = new SettingsService(Path.Combine(directory, "appsettings.json"));

            Assert.False(service.IsConfigured);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task SavingValidSettingsCompletesSetupAndPersistsConfiguration()
    {
        var directory = CreateTemporaryDirectory();
        try
        {
            var settingsPath = Path.Combine(directory, "settings", "appsettings.json");
            var service = new SettingsService(settingsPath);
            var settings = new ApplicationSettings
            {
                MoviesLibraryPath = directory,
                ConnectionString = $"Data Source={Path.Combine(directory, "MovieQuotes.db")}"
            };

            await service.SaveAsync(settings);

            Assert.True(service.IsConfigured);
            Assert.True(File.Exists(settingsPath));
            Assert.True(new SettingsService(settingsPath).IsConfigured);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void InvalidSettingsFileRequiresSetup()
    {
        var directory = CreateTemporaryDirectory();
        try
        {
            var settingsPath = Path.Combine(directory, "appsettings.json");
            File.WriteAllText(settingsPath, "{");

            var service = new SettingsService(settingsPath);

            Assert.False(service.IsConfigured);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private static string CreateTemporaryDirectory()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"MovieQuotes.SettingsTests.{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        return directory;
    }
}
