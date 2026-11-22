namespace MovieQuotes.UI.Features.Settings;

using Avalonia.Platform.Storage;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MovieQuotes.UI.Services;
using MovieQuotes.UI.ViewModels;

public partial class SettingsViewModel : PageViewModelBase
{
    [ObservableProperty]
    private bool _isOllamaIntegrationEnabled;

    public SettingsService Settings { get; }
    private readonly IFilesService? filesService;
    private readonly INotificationService notification;

    public SettingsViewModel(NavigationService nav, SettingsService settings, IFilesService filesService, INotificationService notification) : base(nav)
    {
        Settings = settings;
        this.filesService = filesService;
        this.notification = notification;
        IsOllamaIntegrationEnabled = Settings.Current.EnableOllamaIntegration;
    }

    public override string Title => "Settings";

    partial void OnIsOllamaIntegrationEnabledChanged(bool value)
    {
        Settings.Current.EnableOllamaIntegration = value;
    }

    [RelayCommand]
    private async Task ChooseMoviesLibraryFolderAsync()
    {
        if (filesService is null)
            return;

        var folder = await filesService.OpenFolderAsync("Select movies library folder");
        var path = folder?.TryGetLocalPath();
        if (!string.IsNullOrWhiteSpace(path))
            Settings.Current.MoviesLibraryPath = path;
    }

    [RelayCommand]
    private async Task ChooseVideoCacheFolderAsync()
    {
        if (filesService is null)
            return;

        var folder = await filesService.OpenFolderAsync("Select video cache folder",this.Settings.Current.AppDataFolderPath);
        var path = folder?.TryGetLocalPath();
        if (!string.IsNullOrWhiteSpace(path))
            Settings.Current.VideoCacheFolderPath = path;
    }

    [RelayCommand]
    private async Task ChooseAICacheFolderAsync()
    {
        if (filesService is null)
            return;

        var folder = await filesService.OpenFolderAsync("Select AI cache folder",this.Settings.Current.AppDataFolderPath);
        var path = folder?.TryGetLocalPath();
        if (!string.IsNullOrWhiteSpace(path))
            Settings.Current.AICacheDirectory = path;
    }

    [RelayCommand]
    async Task SaveSettingsAsync()
    {
        await Settings.SaveAsync(Settings.Current); 
        notification.ShowSuccess("Settings", "Settings saved successfully.");
    }

}