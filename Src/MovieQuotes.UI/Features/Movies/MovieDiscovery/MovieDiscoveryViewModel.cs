namespace MovieQuotes.UI.Features.Movies.MovieDiscovery;

using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MovieQuotes.Application.Features.Movies.Commands;
using MovieQuotes.Application.Features.Movies.Models;
using MovieQuotes.Application.Features.Movies.Queries;
using MovieQuotes.UI.Features.Movies.CreateMovie;
using MovieQuotes.UI.Services;
using MovieQuotes.UI.ViewModels;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

public partial class MovieDiscoveryViewModel : ViewModelBase
{
    private readonly IFilesService? filesService;
    private readonly SettingsService? settings;
    private readonly GetExistedMovieFolderQueryHandler? GetExistedMovieFolderNamesHandler;
    private readonly CreateMovieCommandHandler? createMovieHandler;

    public ObservableCollection<DiscoveredMovieModel> OutOfSyncMovies { get; } = [];

    [ObservableProperty]
    private string _baseFolder = string.Empty;

    [ObservableProperty]
    private int _progress;

    [ObservableProperty]
    private int _totalToImport;

    [ObservableProperty]
    private bool _isImporting;

    public bool NeedToSync => OutOfSyncMovies.Count > 0 || HasErrors;
    public bool HasErrors => ErrorMessages.Count > 0;
    public bool HasDiscoveredMovies => OutOfSyncMovies.Count > 0;

    public override string Title => "Movie discovery";

    public event Action<MovieInfo>? MovieImported;

    [System.Obsolete("For design-time use only")]
    public MovieDiscoveryViewModel() : base()
    {
        OutOfSyncMovies.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(NeedToSync));
            OnPropertyChanged(nameof(HasDiscoveredMovies));
        };
        ErrorMessages.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(HasErrors));
            OnPropertyChanged(nameof(NeedToSync));
        };
        OutOfSyncMovies.Add(new(new MovieInfo
        {
            Title = "Inception",
            Year = 2010,
            CoverUrl = "e:/inception.jpg",
            Description = "Your mind is the scene of the crime."
        }));
        OutOfSyncMovies.Add(new(new MovieInfo
        {
            Title = "Interstellar",
            Year = 2014,
            CoverUrl = "e:/interstellar.jpg",
            Description = "Mankind was born to explore the universe."
        }));
    }

    public MovieDiscoveryViewModel(
        IFilesService filesService,
        SettingsService settings,
        GetExistedMovieFolderQueryHandler handler,
        CreateMovieCommandHandler createMovieHandler,
        NavigationService navigationService) : base(navigationService)
    {
        this.filesService = filesService;
        this.settings = settings;
        this.GetExistedMovieFolderNamesHandler = handler;
        this.createMovieHandler = createMovieHandler;

        OutOfSyncMovies.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(NeedToSync));
            OnPropertyChanged(nameof(HasDiscoveredMovies));
        };
        ErrorMessages.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(HasErrors));
            OnPropertyChanged(nameof(NeedToSync));
        };
    }

    public async Task InitializeAsync()
    {
        if (settings is null || filesService is null)
            return;

        if (!settings.Current.EnableMovieAutoDiscovery)
            return;

        var folderPath = settings.Current.MoviesLibraryPath;
        BaseFolder = folderPath;
        if (string.IsNullOrWhiteSpace(folderPath))
            return;

        var folder = await filesService.ConvertToStorageFolder(folderPath);
        if (folder is null)
        {
            ErrorMessages.Add($"Could not access the movies folder: {folderPath}");
            return;
        }

        await DiscoverMoviesAsync(folder);
    }


    [RelayCommand]
    private async Task ChooseFolderAsync()
    {
        if (filesService is null)
            return;

        try
        {
            var folder = await filesService.OpenFolderAsync("Select movies folder", BaseFolder);
            if (folder is null)
                return;

            BaseFolder = folder.TryGetLocalPath() ?? BaseFolder;
            await DiscoverMoviesAsync(folder);
        }
        catch (Exception exception) when (
            exception is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            HandleErrors(exception);
        }
    }

    [RelayCommand]
    private async Task ImportAllAsync()
    {
        if (createMovieHandler is null || IsImporting)
            return;

        IsBusy = true;
        IsImporting = true;
        Progress = 0;
        try
        {
            // dequeue all discovered movies and import them
            while (discoveredMoviesQueue.Count > 0)
            {
                var discoveredMovie = discoveredMoviesQueue.Dequeue();
                var command = await discoveredMovie.ToCreateMovieCommandAsync();
                var result = await createMovieHandler.Handle(command, CancellationToken.None);

                if (result.IsError)
                {
                    HandleErrors(result.Errors);
                    continue;
                }
                Progress++;
                MovieImported?.Invoke(result.Payload!);
            }

            // import all movies in out of sync list
            foreach (var movie in OutOfSyncMovies.ToList())
            {
                var command = await movie.ToCreateMovieCommandAsync();
                var result = await createMovieHandler.Handle(command, CancellationToken.None);

                if (result.IsError)
                {
                    HandleErrors(result.Errors);
                    continue;
                }
                Progress++;
                MovieImported?.Invoke(result.Payload!);
            }

            // End of import;
            
        }
        catch (Exception exception) when (
            exception is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            HandleErrors(exception);
        }
        finally
        {
            IsImporting = false;
            IsBusy = false;
        }
    }

    public void RemoveDiscoveredMovie(MovieInfo movie)
    {
        var found = OutOfSyncMovies.FirstOrDefault(item =>
            item.Title == movie.Title || item.FolderName == movie.FolderName);
        if (found is not null)
            OutOfSyncMovies.Remove(found);
    }

    [RelayCommand]
    private async Task AddMovieToDB(DiscoveredMovieModel movie)
    {
        await movie.FullLoadAsync();
        NavigationService.NavigateTo<NewMovieViewModel>(movie.ToMovieInfo());
    }

    Queue<DiscoveredMovieModel> discoveredMoviesQueue = new();

    private async Task DiscoverMoviesAsync(IStorageFolder folder)
    {
        if (GetExistedMovieFolderNamesHandler is null)
            return;

        OutOfSyncMovies.Clear();
        ErrorMessages.Clear();
        Progress = 0;
        TotalToImport = 0;

        try
        {
            var movieFolders = new System.Collections.Generic.List<IStorageFolder>();
            await foreach (var item in folder.GetItemsAsync())
            {
                if (item is IStorageFolder movieFolder)
                    movieFolders.Add(movieFolder);
            }

            var query = new GetExistedMovieFolderQuery();
            var result = await GetExistedMovieFolderNamesHandler.Handle(query, CancellationToken.None);
            if (result.IsError)
            {
                HandleErrors(result.Errors);
                return;
            }

            TotalToImport = movieFolders.Count - (result.Payload?.Count ?? 0);

            foreach (var movieFolder in movieFolders)
            {
                if (result.Payload?.Contains(movieFolder.Name) ?? false)
                    continue;

                try
                {
                    var discoveredMovie = await DiscoveredMovieModel.ExtractDiscoveredMovieModelAsync(movieFolder);
                    discoveredMoviesQueue.Enqueue(discoveredMovie);
                }
                catch (Exception exception) when (
                    exception is IOException or UnauthorizedAccessException or ArgumentException or JsonException)
                {
                    ErrorMessages.Add($"Could not read '{movieFolder.Name}': {exception.Message}");
                }
            }
            await LoadMoreMoviesAsync();


        }
        catch (Exception exception) when (
            exception is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            HandleErrors(exception);
        }
    }

    public async Task LoadMoreMoviesAsync()
    {
        if (discoveredMoviesQueue.Count == 0)
            return;

        IsBusy = true;
        try
        {

            var batchSize = 10;
            for (int i = 0; i < batchSize && discoveredMoviesQueue.Count > 0; i++)
            {
                var discoveredMovie = discoveredMoviesQueue.Dequeue();
                await discoveredMovie.FullLoadAsync();
                OutOfSyncMovies.Add(discoveredMovie);
            }
        }
        catch (Exception exception) when (
            exception is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            HandleErrors(exception);
        }
        finally
        {
            IsBusy = false;
        }
    }



}
