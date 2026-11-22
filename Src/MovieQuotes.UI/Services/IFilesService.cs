namespace MovieQuotes.UI.Services;

using Avalonia.Platform.Storage;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IFilesService
{
    public Task<IStorageFolder?> OpenFolderAsync(string title = "select folder",string? suggestedStartLocation = null);
    public Task<IStorageFile?> OpenFileAsync(string title="select file", IReadOnlyList<FilePickerFileType>? type = null);
    public Task<IStorageFile?> SaveFileAsync();

    public Task<IStorageFolder?> ConvertToStorageFolder(string path);

    public bool ExploreFile(string filePath);

}