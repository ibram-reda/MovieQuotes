namespace MovieQuotes.UI.Features.Study;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MovieQuotes.Application.Features.Study.GetStudies;
using MovieQuotes.Application.Features.Study.UpdateStudyProgress;
using MovieQuotes.Domain.Models;
using MovieQuotes.UI.Services;
using MovieQuotes.UI.ViewModels;

public partial class RecognitionViewModel : PageViewModelBase
{
    public override string Title => "Recognition Study";

    [ObservableProperty]
    private StudyPhrase? currentPhrase;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DisplayCardIndex))]
    private int currentPhraseIndex = 0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DisplayCardIndex))]
    private int totalPhrases = 0;

    public int DisplayCardIndex => Math.Min(CurrentPhraseIndex + 1, TotalPhrases);

    [ObservableProperty]
    private bool detailsRevealed;

    [ObservableProperty]
    private bool isVideoVisible;

    [ObservableProperty]
    private string? errorMessage;

    private readonly GetStudiesQueryHandler getStudiesHandler;
    private readonly UpdateStudyProgressCommandHandler updateStudyProgressHandler;
    private readonly MediaService mediaService;

    private readonly List<StudyPhrase> phrases = new();
    private int reviewedCount = 0;
    public LibVLCSharp.Shared.MediaPlayer? MainMediaPlayer => mediaService?.VideoPlayer;

    [Obsolete("For design-time use only")]
    public RecognitionViewModel() : base()
    {
        mediaService = null!;
        if (!Design.IsDesignMode)
            throw new Exception("this is allowed in designMode only");
    }

    public RecognitionViewModel(
        GetStudiesQueryHandler getStudiesHandler,
        UpdateStudyProgressCommandHandler updateStudyProgressHandler,
        NavigationService navigationService,
        MediaService mediaService)
        : base(navigationService)
    {
        this.getStudiesHandler = getStudiesHandler;
        this.updateStudyProgressHandler = updateStudyProgressHandler;
        this.mediaService = mediaService;
    }

    public async override Task InitAsync(object? parameter = null)
    {
        await LoadPhrasesAsync();
    }

    [RelayCommand]
    private async Task LoadPhrasesAsync()
    {
        try
        {
            IsBusy = true;
            ErrorMessage = null;
            phrases.Clear();
            CurrentPhraseIndex = 0;
            reviewedCount = 0;
            DetailsRevealed = false;
            StopPhraseVideo();

            var query = new GetStudiesQuery(StudyType.Recognition);
            var result = await getStudiesHandler.Handle(query, CancellationToken.None);

            if (result.IsSuccess && result.Payload != null)
            {
                foreach (var phrase in result.Payload)
                {
                    phrases.Add(phrase);
                }

                TotalPhrases = phrases.Count;

                if (TotalPhrases > 0)
                {
                    LoadCurrentPhrase();
                }
                else
                {
                    ErrorMessage = "No recognition exercises available. Please create study materials first.";
                }
            }
            else if (result.IsError)
            {
                ErrorMessage = "Failed to load recognition exercises.";
                foreach (var error in result.Errors)
                {
                    ErrorMessages.Add($"{error.Code}: {error.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"An error occurred: {ex.Message}";
            ErrorMessages.Add(ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void LoadCurrentPhrase()
    {
        if (CurrentPhraseIndex < phrases.Count)
        {
            StopPhraseVideo();
            CurrentPhrase = phrases[CurrentPhraseIndex];
            DetailsRevealed = false;
        }
    }

    [RelayCommand]
    private void RevealDetails()
    {
        if (CurrentPhrase is not null)
            DetailsRevealed = true;
    }

    [RelayCommand]
    private void ShowPhraseVideo()
    {
        var videoPath = CurrentPhrase?.MoviePhrase?.VideoPath;
        if (!DetailsRevealed || string.IsNullOrWhiteSpace(videoPath))
        {
            ErrorMessage = "No video is available for this phrase.";
            return;
        }

        try
        {
            mediaService.PlayVideo(videoPath);
            IsVideoVisible = true;
            ErrorMessage = null;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Could not play the phrase video: {ex.Message}";
            ErrorMessages.Add(ex.Message);
        }
    }

    [RelayCommand]
    private void TogglePhraseVideoPlayback()
    {
        if (!IsVideoVisible)
            return;

        var player = mediaService.VideoPlayer;
        if (player.State == LibVLCSharp.Shared.VLCState.Ended)
        {
            player.Stop();
            player.Play();
        }
        else if (player.IsPlaying)
        {
            player.Pause();
        }
        else
        {
            player.Play();
        }
    }

    private void StopPhraseVideo()
    {
        if (!IsVideoVisible)
            return;

        mediaService.VideoPlayer.Stop();
        IsVideoVisible = false;
    }

    [RelayCommand]
    private async Task ReviewAgainAsync()
    {
        await ReviewCurrentPhraseAsync(ReviewQuality.CompleteFailure);
    }

    [RelayCommand]
    private async Task ReviewHardAsync()
    {
        await ReviewCurrentPhraseAsync(ReviewQuality.Difficult);
    }

    [RelayCommand]
    private async Task ReviewGoodAsync()
    {
        await ReviewCurrentPhraseAsync(ReviewQuality.Good);
    }

    [RelayCommand]
    private async Task ReviewPerfectAsync()
    {
        await ReviewCurrentPhraseAsync(ReviewQuality.Perfect);
    }

    private async Task ReviewCurrentPhraseAsync(ReviewQuality reviewQuality)
    {
        if (CurrentPhrase is null || !DetailsRevealed || IsBusy)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = null;

            if (CurrentPhrase.ProgressId > 0)
            {
                var result = await updateStudyProgressHandler.Handle(
                    new UpdateStudyProgressCommand(CurrentPhrase.ProgressId, (int)reviewQuality),
                    CancellationToken.None);

                if (result.IsError)
                {
                    HandleErrors(result.Errors);
                    ErrorMessage = "Failed to update study progress.";
                    return;
                }
            }

            reviewedCount++;

            if (CurrentPhraseIndex < TotalPhrases - 1)
            {
                CurrentPhraseIndex++;
                LoadCurrentPhrase();
            }
            else
            {
                StopPhraseVideo();
                CurrentPhrase = null;
                ErrorMessage = $"Study session complete! You reviewed {reviewedCount} cards.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"An error occurred: {ex.Message}";
            ErrorMessages.Add(ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task RestartAsync()
    {
        await LoadPhrasesAsync();
    }
}
