namespace MovieQuotes.UI.Features.Movies.MovieDiscovery;

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using MovieQuotes.Application.Features.Movies.Commands;
using MovieQuotes.Application.Features.Movies.Models;

public sealed partial class DiscoveredMovieModel: ObservableObject
{
    private IStorageFolder? _storageFolder;
    public bool IsFullyLoaded = false;
    public string Title { get; set; }
    public string? Description { get; set; }
    public string BaseFolderDir { get; set;}
    public string LocalPath { get;  set; }
    public string? IMDBId { get; set;}
    [ObservableProperty] string? _CoverUrl;
    public int? Year { get; set;}
    public string FolderName { get; set; }

    

    public DiscoveredMovieModel()
    {
        Title = string.Empty;
        BaseFolderDir = string.Empty;
        LocalPath = string.Empty;
        FolderName = string.Empty;
    }

    public DiscoveredMovieModel(MovieInfo movie)
    {
        Title = movie.Title;
        Description = movie.Description;
        BaseFolderDir = movie.BaseFolderDir;
        LocalPath = movie.LocalPath;
        IMDBId = movie.IMDBId;
        CoverUrl = movie.CoverUrl;
        Year = movie.Year;
        FolderName = movie.FolderName;
    }

    public MovieInfo ToMovieInfo()
    {
        return new MovieInfo
        {
            Title = Title,
            Description = Description,
            BaseFolderDir = BaseFolderDir,
            LocalPath = LocalPath,
            IMDBId = IMDBId,
            CoverUrl = CoverUrl,
            Year = Year,
            FolderName = FolderName
        };
    }

    public static async Task<DiscoveredMovieModel> ExtractDiscoveredMovieModelAsync(IStorageFolder movieBaseFolder)
    {
        var movie = new DiscoveredMovieModel
        {
            _storageFolder = movieBaseFolder,
            BaseFolderDir = (await movieBaseFolder.GetParentAsync())?.TryGetLocalPath() ?? string.Empty,
            FolderName = movieBaseFolder.Name,
            Title = GetTitleFromFolderName(movieBaseFolder.Name),
            Year = GetYearFromFolderName(movieBaseFolder.Name),
        };

        return movie;
    }

    public async Task FullLoadAsync()
    {
        if(this.IsFullyLoaded)
            return;
        await foreach (var item in this._storageFolder?.GetItemsAsync() ?? AsyncEnumerable.Empty<IStorageItem>())
        {
            if (item is IStorageFile file)
            {
                var path = file.TryGetLocalPath();
                if (string.IsNullOrWhiteSpace(path))
                    continue;

                if (file.Name == $"info.json")
                {
                    var root = JsonNode.Parse(await File.ReadAllTextAsync(path));
                    this.IMDBId = (string?)root["IMDBId"]??"";
                    this.Description = (string?)root["Description"]??"";
                }

                switch (Path.GetExtension(file.Name).ToLowerInvariant())
                { 
                    case ".mp4":
                    case ".mkv":
                    case ".avi":
                        this.LocalPath = path;
                        break;
                    case ".jpg":
                    case ".webp":
                        this.CoverUrl = path;
                        break;
                }
            }
        }
        this.IsFullyLoaded = true;
    }

    public  async Task<CreateMovieCommand> ToCreateMovieCommandAsync()
    {
        await this.FullLoadAsync();

        return new CreateMovieCommand(
            BaseFolderDir,
            FolderName,
            Title,
            Year ?? 0,
            LocalPath,
            Description ?? "",
            IMDBId ?? "",
            CoverUrl ?? ""
        );
    }
    private static string GetTitleFromFolderName(string folderName)
    {
        var index = folderName.IndexOf('(');
        return index < 0 ? folderName : folderName[..index].Trim();
    }

    private static int GetYearFromFolderName(string folderName)
    {
        var match = Regex.Match(folderName, @"\(([0-9]{4})\)$");
        if (int.TryParse(match.Groups[1].Value, out var year))
            return year;

        throw new ArgumentException($"Cannot determine the release year from '{folderName}'.", nameof(folderName));
    }
}
