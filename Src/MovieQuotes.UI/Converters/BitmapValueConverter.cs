namespace MovieQuotes.UI.Converters;

using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.IO;

public class BitmapValueConverter : IValueConverter
{
    public static BitmapValueConverter Instance { get; } = new();

    private static readonly Bitmap DefaultImage = new(
        AssetLoader.Open(new Uri("avares://MovieQuotes.UI/Assets/PhotoNotFound.jpg")));

    private static readonly ConcurrentDictionary<string, Bitmap> BitmapCache = new();

    public BitmapValueConverter() { }

    public object? Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        if (value is not string path || string.IsNullOrWhiteSpace(path))
            return DefaultImage;

        try
        {
            return BitmapCache.GetOrAdd(path, LoadBitmap);
        }
        catch
        {
            return DefaultImage;
        }
    }

    private static Bitmap LoadBitmap(string path)
    {
        if (!File.Exists(path))
            return DefaultImage;

        return new Bitmap(path);
    }

    public object ConvertBack(
        object value,
        Type targetType,
        object parameter,
        CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}