using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using MovieQuotes.UI.Models;
using System.ComponentModel;
using Serilog;
namespace MovieQuotes.UI.Services;


public sealed class SettingsService : INotifyPropertyChanged
{ 
    private readonly string _settingsFilePath;

    public event PropertyChangedEventHandler? PropertyChanged;

    public ApplicationSettings Current { get; private set; }
    public bool IsConfigured { get; private set; }

    public SettingsService(string settingsFilePath)
    { 
        _settingsFilePath =  settingsFilePath;
        Current = Load();
        IsConfigured = ValidateConfiguration(Current) is null;
    }

    public async Task SaveAsync( ApplicationSettings settings,
        CancellationToken cancellationToken = default)
    {
        var settingsDirectory = Path.GetDirectoryName(_settingsFilePath)
            ?? throw new InvalidOperationException("The settings file path has no parent directory.");
        Directory.CreateDirectory(settingsDirectory);

        var temporaryFilePath = $"{_settingsFilePath}.{Guid.NewGuid():N}.tmp";
        try
        {
            await using (var stream = new FileStream(
                temporaryFilePath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                await JsonSerializer.SerializeAsync(
                    stream, settings,
                    cancellationToken: cancellationToken);
            }

            File.Move(temporaryFilePath, _settingsFilePath, overwrite: true);
            Current = settings;
            IsConfigured = ValidateConfiguration(settings) is null;
            OnPropertyChanged(nameof(Current));
            OnPropertyChanged(nameof(IsConfigured));
        }
        finally
        {
            if (File.Exists(temporaryFilePath))
            {
                try
                {
                    File.Delete(temporaryFilePath);
                }
                catch (IOException exception)
                {
                    Log.Warning(exception, "Could not remove temporary settings file {SettingsFilePath}", temporaryFilePath);
                }
                catch (UnauthorizedAccessException exception)
                {
                    Log.Warning(exception, "Could not remove temporary settings file {SettingsFilePath}", temporaryFilePath);
                }
            }
        }
    }

    private ApplicationSettings Load()
    {
        if (!File.Exists(_settingsFilePath))
            return new ApplicationSettings();

        try
        {
            var json = File.ReadAllText(_settingsFilePath);
            return JsonSerializer.Deserialize<ApplicationSettings>(json)
                ?? new ApplicationSettings();
        }
        catch (JsonException exception)
        {
            Log.Warning(exception, "Settings file {SettingsFilePath} is invalid; first-run setup will be shown", _settingsFilePath);
            return new ApplicationSettings();
        }
        catch (IOException exception)
        {
            Log.Warning(exception, "Could not read settings file {SettingsFilePath}; first-run setup will be shown", _settingsFilePath);
            return new ApplicationSettings();
        }
        catch (UnauthorizedAccessException exception)
        {
            Log.Warning(exception, "Could not read settings file {SettingsFilePath}; first-run setup will be shown", _settingsFilePath);
            return new ApplicationSettings();
        }
    }

    public static string? ValidateConfiguration(ApplicationSettings settings)
    {
        if (string.IsNullOrWhiteSpace(settings.MoviesLibraryPath) ||
            !Directory.Exists(settings.MoviesLibraryPath))
        {
            return "Choose an existing movies library folder.";
        }

        if (string.IsNullOrWhiteSpace(settings.ConnectionString))
            return "Enter a SQLite database connection string.";

        try
        {
            var connectionString = new SqliteConnectionStringBuilder(settings.ConnectionString);
            if (string.IsNullOrWhiteSpace(connectionString.DataSource) ||
                connectionString.DataSource == ":memory:")
            {
                return "Use a persistent SQLite database file.";
            }
        }
        catch (ArgumentException)
        {
            return "Enter a valid SQLite database connection string.";
        }
        catch (FormatException)
        {
            return "Enter a valid SQLite database connection string.";
        }

        return null;
    }

    internal async Task SetDarkMode(bool value)
    {
        Current.IsDarkMode = value;
        if (App.Current is { } app)
        {
            app.RequestedThemeVariant = value ? Avalonia.Styling.ThemeVariant.Dark : Avalonia.Styling.ThemeVariant.Light;
        }
        OnPropertyChanged(nameof(Current.IsDarkMode));

        await SaveAsync(Current);
    }

    private void OnPropertyChanged(string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}