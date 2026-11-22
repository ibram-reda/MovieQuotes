using System;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using MovieQuotes.AI;
using MovieQuotes.Application.Common.Models;

namespace MovieQuotes.UI.Models;


public sealed partial class ApplicationSettings : ObservableObject
{
    // User preferences
    [ObservableProperty] string _MoviesLibraryPath = string.Empty;
    [ObservableProperty] string _VideoCacheFolderPath = string.Empty;
    [ObservableProperty] int _SubtitleFontSize = 24;
    [ObservableProperty] bool _IsDarkMode = true;
    [ObservableProperty] bool _EnableMovieAutoDiscovery = true;

    [ObservableProperty] string _AppDataFolderPath = string.Empty;

    // User-provided configuration
    [ObservableProperty] string _TmdbApiKey = string.Empty;
    [ObservableProperty] string _ConnectionString = string.Empty;

    // LLM Configuration
    [ObservableProperty] bool _EnableOllamaIntegration = false;
    [ObservableProperty] string _OllamaApiUrl = string.Empty;
    [ObservableProperty] string _OllamaModelName = string.Empty;
    [ObservableProperty] string _AICacheDirectory = string.Empty;

    public ApplicationSettings()
    {
        AppDataFolderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MovieQuotes");
        VideoCacheFolderPath = Path.Combine(AppDataFolderPath, "VideoCache");
        ConnectionString = $"Data Source={Path.Combine(AppDataFolderPath, "MovieQuotes.db")}";
    }

    public AppSettings ToAppSettings()
    {
        return new AppSettings
        {
            TmdbApiKey = this.TmdbApiKey,
            ConnectionString = this.ConnectionString,
            LLMSettings = new LLMService.LLMSettings(
                EnableOllamaIntegration: this.EnableOllamaIntegration,
                OllamaApiUrl: this.OllamaApiUrl,
                ModelName: this.OllamaModelName,
                AICacheDirectory: this.AICacheDirectory
            ),
            VideoCashPath = this.VideoCacheFolderPath,
            EnableOllamaIntegration = this.EnableOllamaIntegration
        };
    }
}