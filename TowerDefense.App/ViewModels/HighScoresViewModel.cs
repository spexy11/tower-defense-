using System.Collections.Generic;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using TowerDefense.App.Messages;
using TowerDefense.Core.Scores;

namespace TowerDefense.App.ViewModels;

public partial class HighScoresViewModel : ViewModelBase
{
    private readonly IMessenger _messenger;

    public string Title { get; }
    public IReadOnlyList<ScoreLineViewModel> Lines { get; }

    public bool IsEmpty => Lines.Count == 0 && ErrorMessage == null;

    public string? ErrorMessage { get; }
    public bool HasError => ErrorMessage != null;

    public HighScoresViewModel(IMessenger messenger, IScoreRepository scoreRepository, string title)
    {
        _messenger = messenger;
        Title = title;

        try
        {
            var highScores = new HighScores(scoreRepository);
            Lines = highScores.Top
                .Select((entry, index) => new ScoreLineViewModel(index + 1, entry))
                .ToList();
        }
        catch (InvalidDataException ex)
        {
            Lines = [];
            ErrorMessage = $"Impossible de lire les scores : {ex.Message}";
        }
    }

    [RelayCommand]
    private void BackToMenu()
    {
        _messenger.Send(new NavigationMessage(new MenuViewModel(_messenger)));
    }
}