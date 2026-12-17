using System;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using MovieQuotes.UI.Features.Study;

namespace MovieQuotes.UI.Features.Study;

public partial class RecognitionView : UserControl
{
    private RecognitionViewModel? observedViewModel;
    private bool? isWideLayout;

    public RecognitionView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public void UserControl_Loaded(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (this.DataContext is RecognitionViewModel vm)
        {
            if (observedViewModel != vm)
            {
                if (observedViewModel is not null)
                    observedViewModel.PropertyChanged -= ViewModel_PropertyChanged;

                observedViewModel = vm;
                observedViewModel.PropertyChanged += ViewModel_PropertyChanged;
            }

            vm.InitAsync();
        }

        UpdateCardLayout(this.FindControl<Grid>("CardLayout")?.Bounds.Width ?? 0);
        Focus();
    }

    private void UserControl_Unloaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (observedViewModel is not null)
        {
            observedViewModel.PropertyChanged -= ViewModel_PropertyChanged;
            observedViewModel = null;
        }
    }

    private void CardLayout_SizeChanged(object? sender, SizeChangedEventArgs e)
    {
        UpdateCardLayout(e.NewSize.Width);
    }

    private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(RecognitionViewModel.IsVideoVisible))
            UpdateCardLayout(this.FindControl<Grid>("CardLayout")?.Bounds.Width ?? 0);
        if (e.PropertyName == nameof(RecognitionViewModel.DetailsRevealed))
            AdjestSizeOfContent(observedViewModel?.DetailsRevealed ?? false);
            
    }

    private void AdjestSizeOfContent(bool Small)
    {
        int fontSize = Small ? 22 : 32;
        this.FindControl<TextBlock>("ContentTextBlock").FontSize = fontSize;

    }

    private void UpdateCardLayout(double width)
    {
        if (this.FindControl<Grid>("CardLayout") is not { } cardLayout
            || this.FindControl<StackPanel>("CardDetails") is not { } cardDetails
            || this.FindControl<Border>("PhraseVideoContainer") is not { } videoContainer
            || this.FindControl<Grid>("ReviewOptionsGrid") is not { } reviewOptions)
        {
            return;
        }

        var isWide = width >= 600;
        var videoIsVisible = DataContext is RecognitionViewModel vm && vm.IsVideoVisible;

        if (isWideLayout != isWide)
        {
            cardLayout.ColumnDefinitions[1].Width = isWide
                ? new GridLength(1, GridUnitType.Star)
                : new GridLength(0);
            isWideLayout = isWide;
        }

        Grid.SetColumn(videoContainer, isWide ? 1 : 0);
        Grid.SetRow(videoContainer, isWide ? 0 : 1);
        Grid.SetColumnSpan(cardDetails, isWide && videoIsVisible ? 1 : (isWide ? 2 : 1));
        Grid.SetRow(reviewOptions, isWide || !videoIsVisible ? 1 : 2);
        Grid.SetColumnSpan(reviewOptions, isWide ? 2 : 1);

        var videoWidth = isWide ? Math.Max(0, (width - cardLayout.ColumnSpacing) / 2) : width;
        videoContainer.Height = Math.Max(180, videoWidth * 9 / 16);
    }

    private void UserControl_KeyDown(object? sender, KeyEventArgs e)
    {
        if (DataContext is not RecognitionViewModel vm)
            return;

        if (e.Key == Key.Up)
        {
            if (!vm.DetailsRevealed)
                vm.RevealDetailsCommand.Execute(null);
            else if (!vm.IsVideoVisible)
            {
                vm.ShowPhraseVideoCommand.Execute(null);
                Focus();
            }

            e.Handled = true;
            return;
        }

        if (e.Key == Key.Space && vm.IsVideoVisible)
        {
            vm.TogglePhraseVideoPlaybackCommand.Execute(null);
            Focus();
            e.Handled = true;
            return;
        }

        if (!vm.DetailsRevealed)
            return;

        Button? reviewButton = e.Key switch
        {
            Key.NumPad0 => this.FindControl<Button>("ReviewAgainButton"),
            Key.NumPad1 => this.FindControl<Button>("ReviewHardButton"),
            Key.NumPad2 => this.FindControl<Button>("ReviewGoodButton"),
            Key.NumPad3 => this.FindControl<Button>("ReviewPerfectButton"),
            _ => null
        };

        if (reviewButton is { IsEnabled: true })
        {
            reviewButton.Focus();
            e.Handled = true;
        }
    }

    private void ReviewOption_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Focus();
    }
}
