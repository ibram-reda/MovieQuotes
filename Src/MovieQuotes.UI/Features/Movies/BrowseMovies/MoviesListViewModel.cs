namespace MovieQuotes.UI.Features.Movies.BrowseMovies;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MovieQuotes.Application.Features.Movies.Models;
using MovieQuotes.Application.Features.Movies.Queries;
using MovieQuotes.UI.Features.Movies.MovieDiscovery;
using MovieQuotes.UI.Services;
using MovieQuotes.UI.ViewModels;
using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;


public partial class MoviesListViewModel : PageViewModelBase
{
    private readonly GetAllMoviesQueryHandler? getAllMoviesHandler;
    private readonly SettingsService? settings;

    public ObservableCollection<MovieCardViewModel> DBMovies { get; } = new();
    public MovieDiscoveryViewModel MovieDiscovery { get; }
    [ObservableProperty] string? filterText;
    [ObservableProperty] int totalCountOfMovieInDB = 0;
    [ObservableProperty] bool _isInit = false;
    [ObservableProperty] bool _IsDiscoveryVisible = true;

    public override string Title => "🎥 movie List";

    [System.Obsolete("For design time only")]
    public MoviesListViewModel()
    {
        MovieDiscovery = new MovieDiscoveryViewModel();

        this.DBMovies.Add(new() { MovieTitle = "The Shawshank Redemption", ReleaseYear = 1994, CoverUrl = "e:/cover.jpg", Tagline = "Fear can hold you prisoner. Hope can set you free." });
        this.DBMovies.Add(new() { MovieTitle = "The Godfather", ReleaseYear = 1972, CoverUrl = "e:/cover2.jpg", Tagline = "An offer you can't refuse." });
        this.DBMovies.Add(new() { MovieTitle = "The Dark Knight", ReleaseYear = 2008, CoverUrl = "e:/cover3.jpg", Tagline = "Why So Serious?" });
        this.DBMovies.Add(new() { MovieTitle = "Pulp Fiction", ReleaseYear = 1994, CoverUrl = "e:/cover4.jpg", Tagline = "Just because you are a character doesn't mean you have character." });
    }

    public MoviesListViewModel(
        GetAllMoviesQueryHandler getAllMoviesHandler,
        NavigationService nav,
        MovieDiscoveryViewModel movieDiscovery,
        SettingsService settings) : base(nav)
    {
        this.getAllMoviesHandler = getAllMoviesHandler;
        this.settings = settings;
        MovieDiscovery = movieDiscovery;
        MovieDiscovery.MovieImported += movie => DBMovies.Add(new(movie));
    }

    public override async Task InitAsync(object? initValue)
    {
        await this.GetAllMovies(null);
        IsDiscoveryVisible = settings?.Current.EnableMovieAutoDiscovery ?? true;
        if (IsDiscoveryVisible)
            await MovieDiscovery.InitializeAsync();
        IsInit = true;
    }

    [RelayCommand]
    void HideDiscovery()
    {
        IsDiscoveryVisible = false;
    }

    private int _page = 1;
    private bool _hasMoreDate= true;
    [RelayCommand]
    public async Task GetAllMovies(object? pram)
    {
        if (getAllMoviesHandler is null)
            return;

        if(pram is string s && s == "Search")
        {
            // clear every things
            _hasMoreDate = true;
            _page = 1;
            DBMovies.Clear();
        }
        if(!_hasMoreDate)return;
        if(IsBusy) return;
        IsBusy = true;
        var query = new GetAllMoviesQuery(FilterText){PageNumber=_page++};
        query.ItemsPerPage = 60;
        var result = await this.getAllMoviesHandler.Handle(query, CancellationToken.None);
        if (result.IsError)
        {
            foreach (var error in result.Errors)
                ErrorMessages?.Add(error.Message);
            return;
        }
        _hasMoreDate = result.HasNext;
        TotalCountOfMovieInDB = (int)result.Count;
        foreach (var movie in result?.Payload ?? [])
        {
            DBMovies.Add(new(movie));
        }
        IsBusy = false;
    }

}