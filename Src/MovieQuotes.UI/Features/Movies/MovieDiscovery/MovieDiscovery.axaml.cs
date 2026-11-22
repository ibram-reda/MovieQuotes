namespace MovieQuotes.UI.Features.Movies.MovieDiscovery;

using Avalonia.Controls;

public partial class MovieDiscovery : UserControl
{
    public MovieDiscovery()
    {
        InitializeComponent();
    }

    private void ScrollViewer_ScrollChanged(object? sender, Avalonia.Controls.ScrollChangedEventArgs e)
    {
        var offset = scrollViewer.Offset;
        var extent = scrollViewer.Extent;
        var viewport = scrollViewer.Viewport;

        // Check if scrolled to bottom (with a 1000-pixel tolerance)
        var isAtBottom = offset.Y >= extent.Height - viewport.Height - 1000;

        if (isAtBottom)
        {
            if (DataContext is MovieDiscoveryViewModel vm && vm is not null && !vm.IsBusy)
                vm.LoadMoreMoviesAsync();
        }
    }
}
