namespace MovieQuotes.UI.ViewModels;

using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MovieQuotes.UI.Models;
using MovieQuotes.UI.Services;
using Microsoft.Data.Sqlite;
using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

public partial class FirstRunSetupViewModel : ObservableObject
{
    private const int FinalStep = 3;
    private readonly SettingsService settings;
    private readonly IFilesService filesService;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CurrentStepNumber))]
    [NotifyPropertyChangedFor(nameof(IsWelcomeStep))]
    [NotifyPropertyChangedFor(nameof(IsMoviesLibraryStep))]
    [NotifyPropertyChangedFor(nameof(IsAppDataStep))]
    [NotifyPropertyChangedFor(nameof(IsTmdbApiKeyStep))]
    private int _currentStep;

    [ObservableProperty]
    private string _moviesLibraryPath;

    [ObservableProperty]
    private string _appDataFolderPath;

    [ObservableProperty]
    private string _tmdbApiKey;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _isSaving;

    public int CurrentStepNumber => CurrentStep + 1;
    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);
    public bool IsWelcomeStep => CurrentStep == 0;
    public bool IsMoviesLibraryStep => CurrentStep == 1;
    public bool IsAppDataStep => CurrentStep == 2;
    public bool IsTmdbApiKeyStep => CurrentStep == FinalStep;

    public event EventHandler? SetupCompleted;

    public FirstRunSetupViewModel(SettingsService settings, IFilesService filesService)
    {
        this.settings = settings;
        this.filesService = filesService;
        _moviesLibraryPath = settings.Current.MoviesLibraryPath;
        _appDataFolderPath = settings.Current.AppDataFolderPath;
        _tmdbApiKey = settings.Current.TmdbApiKey;
    }

    [RelayCommand]
    private void Next()
    {
        ErrorMessage = string.Empty;

        if (IsMoviesLibraryStep &&
            (string.IsNullOrWhiteSpace(MoviesLibraryPath) || !Directory.Exists(MoviesLibraryPath)))
        {
            ErrorMessage = "Choose an existing movies library folder.";
            return;
        }

        if (IsAppDataStep && !IsValidAppDataFolder(AppDataFolderPath))
        {
            ErrorMessage = "Enter a valid, absolute folder location for app data.";
            return;
        }

        if (CurrentStep < FinalStep)
            CurrentStep++;
    }

    [RelayCommand]
    private void Back()
    {
        if (CurrentStep == 0)
            return;

        CurrentStep--;
        ErrorMessage = string.Empty;
    }

    [RelayCommand]
    private async Task ChooseMoviesLibraryFolderAsync()
    {
        try
        {
            var folder = await filesService.OpenFolderAsync("Select movies library folder");
            var path = folder?.TryGetLocalPath();
            if (!string.IsNullOrWhiteSpace(path))
            {
                MoviesLibraryPath = path;
                ErrorMessage = string.Empty;
            }
        }
        catch (IOException exception)
        {
            ErrorMessage = $"Could not open the folder picker: {exception.Message}";
        }
        catch (UnauthorizedAccessException exception)
        {
            ErrorMessage = $"Could not open the folder picker: {exception.Message}";
        }
        catch (InvalidOperationException exception)
        {
            ErrorMessage = $"Could not open the folder picker: {exception.Message}";
        }
    }

    [RelayCommand]
    private async Task ChooseAppDataFolderAsync()
    {
        try
        {
            var folder = await filesService.OpenFolderAsync(
                "Select app data folder",
                AppDataFolderPath);
            var path = folder?.TryGetLocalPath();
            if (!string.IsNullOrWhiteSpace(path))
            {
                AppDataFolderPath = path;
                ErrorMessage = string.Empty;
            }
        }
        catch (IOException exception)
        {
            ErrorMessage = $"Could not open the folder picker: {exception.Message}";
        }
        catch (UnauthorizedAccessException exception)
        {
            ErrorMessage = $"Could not open the folder picker: {exception.Message}";
        }
        catch (InvalidOperationException exception)
        {
            ErrorMessage = $"Could not open the folder picker: {exception.Message}";
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (IsSaving)
            return;

        var settingsToSave = CreateSettings();
        ErrorMessage = SettingsService.ValidateConfiguration(settingsToSave) ?? string.Empty;
        if (!string.IsNullOrEmpty(ErrorMessage))
            return;

        IsSaving = true;
        try
        {
            await settings.SaveAsync(settingsToSave);
            if (!settings.IsConfigured)
            {
                ErrorMessage = "The settings were saved, but the configuration is still invalid.";
                return;
            }

            SetupCompleted?.Invoke(this, EventArgs.Empty);
        }
        catch (IOException exception)
        {
            ErrorMessage = $"Could not save settings: {exception.Message}";
        }
        catch (UnauthorizedAccessException exception)
        {
            ErrorMessage = $"Could not save settings: {exception.Message}";
        }
        catch (JsonException exception)
        {
            ErrorMessage = $"Could not save settings: {exception.Message}";
        }
        catch (ArgumentException exception)
        {
            ErrorMessage = $"Could not save settings: {exception.Message}";
        }
        finally
        {
            IsSaving = false;
        }
    }

    private ApplicationSettings CreateSettings()
    {
        var current = settings.Current;
        var appDataFolderPath = Path.GetFullPath(AppDataFolderPath.Trim());
        return new ApplicationSettings
        {
            MoviesLibraryPath = MoviesLibraryPath.Trim(),
            VideoCacheFolderPath = Path.Combine(appDataFolderPath, "VideoCache"),
            SubtitleFontSize = current.SubtitleFontSize,
            IsDarkMode = current.IsDarkMode,
            AppDataFolderPath = appDataFolderPath,
            TmdbApiKey = TmdbApiKey.Trim(),
            ConnectionString = new SqliteConnectionStringBuilder
            {
                DataSource = Path.Combine(appDataFolderPath, "MovieQuotes.db")
            }.ToString(),
            OllamaApiUrl = current.OllamaApiUrl,
            OllamaModelName = current.OllamaModelName,
            EnableOllamaIntegration = current.EnableOllamaIntegration,
            AICacheDirectory = string.IsNullOrWhiteSpace(current.AICacheDirectory)
                ? Path.Combine(appDataFolderPath, "AICache")
                : current.AICacheDirectory
        };
    }

    private static bool IsValidAppDataFolder(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !Path.IsPathRooted(path))
            return false;

        try
        {
            _ = Path.GetFullPath(path);
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
        catch (NotSupportedException)
        {
            return false;
        }
        catch (PathTooLongException)
        {
            return false;
        }
    }
}
