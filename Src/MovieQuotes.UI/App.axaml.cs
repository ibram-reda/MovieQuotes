namespace MovieQuotes.UI;

using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Styling; 
using Microsoft.Extensions.DependencyInjection;
using MovieQuotes.UI.Extensions;
using MovieQuotes.UI.Services;
using MovieQuotes.UI.ViewModels;
using MovieQuotes.UI.Views;
using System.IO;
using Serilog;


public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var settingsDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "MovieQuotes");
            var settingsPath = Path.Combine(settingsDirectory, "appsettings.json");
            var settingsService = new SettingsService(settingsPath);

            if (settingsService.IsConfigured)
            {
                try
                {
                    StartMainApplication(desktop, settingsService, showWindow: false);
                }
                catch (Exception exception)
                {
                    Log.Error(exception, "Could not apply database migrations during startup");
                    ShowSetupWindow(desktop, settingsService,
                        $"Could not update the database: {exception.Message}");
                }
            }
            else
            {
                ShowSetupWindow(desktop, settingsService);
            }
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void StartMainApplication(
        IClassicDesktopStyleApplicationLifetime desktop,
        SettingsService settingsService,
        bool showWindow)
    {       
        var mainWindow = new MainWindow();
        var collection = new ServiceCollection();
        collection.AddCommonServices(mainWindow, settingsService);
        Services = collection.BuildServiceProvider();

        RequestedThemeVariant = settingsService.Current.IsDarkMode ? ThemeVariant.Dark : ThemeVariant.Light;
        mainWindow.DataContext = Services.GetRequiredService<MainWindowViewModel>();
        desktop.MainWindow = mainWindow;
        if (showWindow)
            mainWindow.Show();
    }

    private void ShowSetupWindow(
        IClassicDesktopStyleApplicationLifetime desktop,
        SettingsService settingsService,
        string errorMessage = "")
    {
        var setupWindow = new FirstRunSetupWindow();
        var setupViewModel = new FirstRunSetupViewModel(
            settingsService,
            new FilesService(setupWindow))
        {
            ErrorMessage = errorMessage
        };
        setupViewModel.SetupCompleted += (_, _) =>
        {
            try
            {
                DatabaseMigrationService.Apply(settingsService.Current.ConnectionString);
                StartMainApplication(desktop, settingsService, showWindow: true);
                setupWindow.Close();
            }
            catch (Exception exception)
            {
                Log.Error(exception, "Could not apply database migrations after setup");
                setupViewModel.ErrorMessage = $"Could not update the database: {exception.Message}";
            }
        };

        setupWindow.DataContext = setupViewModel;
        desktop.MainWindow = setupWindow;
    }

    public new static App? Current => Application.Current as App;

    /// <summary>
    /// Gets the <see cref="IServiceProvider"/> instance to resolve application services.
    /// </summary>
    public IServiceProvider? Services { get; private set; }
}