using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using TowerDefense.App.Messages;
using TowerDefense.Core.Enemies;
using TowerDefense.Core.Game;
using TowerDefense.Core.Map;
using TowerDefense.Core.Scores;
using TowerDefense.Core.Waves;

namespace TowerDefense.App.ViewModels;

public partial class MenuViewModel : ViewModelBase
{
    private readonly IMessenger _messenger;

    private static readonly string DataFolder = Path.Combine(AppContext.BaseDirectory, "Data");

    private static readonly string ScoresFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TowerDefense");

    private readonly IScoreRepository _scoreRepository = new JsonScoreRepository(Path.Combine(ScoresFolder, "scores.json"));
    private readonly IScoreRepository _endlessScoreRepository = new JsonScoreRepository(Path.Combine(ScoresFolder, "scores-endless.json"));

    [ObservableProperty]
    private bool _isEndless;
    private const int StartingGold = 150;
    private const int StartingBaseHealth = 20;

    private readonly EnemyFactory? _enemyFactory;
    private readonly IReadOnlyList<WaveData> _waves = [];

    public string Title => "Tower Defense";

    public IReadOnlyList<MapChoiceViewModel> Maps { get; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartGameCommand))]
    private MapChoiceViewModel? _selectedMap;

    public string? ErrorMessage { get; }
    public bool HasError => ErrorMessage != null;

    public MenuViewModel(IMessenger messenger)
    {
        _messenger = messenger;

        try
        {
            Maps = MapLoader.LoadAllFromFile(Path.Combine(DataFolder, "maps.json"))
                .Select(map => new MapChoiceViewModel(map))
                .ToList();

            _enemyFactory = EnemyFactory.FromFile(Path.Combine(DataFolder, "enemies.json"));
            _waves = WaveLoader.LoadAllFromFile(Path.Combine(DataFolder, "waves.json"), _enemyFactory.TypeNames);

            SelectedMap = Maps[0];
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or JsonException)
        {
            Maps = [];
            ErrorMessage = $"Impossible de charger la configuration : {ex.Message}";
        }
    }

    [RelayCommand(CanExecute = nameof(CanStartGame))]
    private void StartGame()
    {
        if (SelectedMap == null || _enemyFactory == null)
            return;

        IWaveProvider waves = IsEndless ? new EndlessWaves(_waves) : new FixedWaves(_waves);
        var session = new GameSession(SelectedMap.Map, _enemyFactory, waves,
                                      StartingGold, StartingBaseHealth);

        IScoreRepository scores = IsEndless ? _endlessScoreRepository : _scoreRepository;
        _messenger.Send(new NavigationMessage(new GameViewModel(_messenger, session, scores)));
    }

    private bool CanStartGame() => SelectedMap != null && _enemyFactory != null;

    [RelayCommand]
    private void ShowHighScores()
    {
        _messenger.Send(new NavigationMessage(new HighScoresViewModel(_messenger, _scoreRepository, "Meilleurs scores")));
    }

    [RelayCommand]
    private void ShowEndlessHighScores()
    {
        _messenger.Send(new NavigationMessage(new HighScoresViewModel(_messenger, _endlessScoreRepository, "Meilleurs scores — sans fin")));
    }
}
