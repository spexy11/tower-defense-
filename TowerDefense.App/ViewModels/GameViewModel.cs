using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using TowerDefense.App.Messages;
using TowerDefense.Core.Enemies;
using TowerDefense.Core.Game;
using TowerDefense.Core.Map;
using TowerDefense.Core.Scores;
using TowerDefense.Core.Towers;
using TowerDefense.Core.Towers.Targeting;

namespace TowerDefense.App.ViewModels;

public partial class GameViewModel : ViewModelBase
{
    public const double TileSize = 40;

    private const double MaxDeltaTime = 0.1;

    private readonly IMessenger _messenger;
    private readonly GameSession _session;
    private readonly IScoreRepository _scoreRepository;
    private readonly GameMap _map;
    private readonly GameLoop _loop = new();
    private readonly Dictionary<Enemy, EnemyViewModel> _enemyViews = new();

    public string MapName => _map.Nom;

    public int Columns => _map.Largeur;
    public int Rows => _map.Hauteur;

    public double MapPixelWidth => Columns * TileSize;
    public double MapPixelHeight => Rows * TileSize;

    public IReadOnlyList<TileViewModel> Tiles { get; }

    public ObservableCollection<EnemyViewModel> Enemies { get; } = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(BuildCommand))]
    private TileViewModel? _selectedTile;

    [ObservableProperty]
    private int _gold;

    [ObservableProperty]
    private int _baseHealth;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WaveText))]
    private int _waveNumber;

    public string WaveText => _session.IsEndless ? $"{WaveNumber} (sans fin)" : $"{WaveNumber} / {_session.TotalWaves}";

    [ObservableProperty]
    private int _score;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TimeText))]
    private double _elapsedTime;

    public string TimeText => TimeSpan.FromSeconds(ElapsedTime).ToString(@"mm\:ss");

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PauseButtonText))]
    private bool _isPaused;

    public string PauseButtonText => IsPaused ? "Reprendre" : "Pause";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SpeedButtonText))]
    private double _speed = 1;

    public string SpeedButtonText => Speed == 1 ? "Vitesse x2" : "Vitesse x1";

    public IReadOnlyList<TowerChoiceViewModel> TowerChoices { get; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(BuildCommand))]
    private TowerChoiceViewModel? _selectedTowerChoice;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelectedTower))]
    [NotifyCanExecuteChangedFor(nameof(UpgradeCommand))]
    [NotifyCanExecuteChangedFor(nameof(SellCommand))]
    private TowerViewModel? _selectedTower;

    public bool HasSelectedTower => SelectedTower != null;

    public IReadOnlyList<string> TargetingNames { get; } =
        TargetingOptions.All.Select(option => option.Name).ToList();

    [ObservableProperty]
    private string? _selectedTargeting;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveScoreCommand))]
    private bool _isGameOver;

    [ObservableProperty]
    private string _gameOverTitle = "";

    [ObservableProperty]
    private string _playerName = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveScoreCommand))]
    private bool _isScoreSaved;

    [ObservableProperty]
    private string _saveMessage = "";

    public GameViewModel(IMessenger messenger, GameSession session, IScoreRepository scoreRepository)
    {
        _messenger = messenger;
        _session = session;
        _scoreRepository = scoreRepository;
        _map = session.Map;
        Tiles = CreateTiles(_map);
        TowerChoices = _session.Towers.Types
            .Select(info => new TowerChoiceViewModel(info))
            .ToList();
        SelectedTowerChoice = TowerChoices[0];

        _loop.Tick += OnTick;
        _session.EnemySpawned += OnEnemySpawned;
        _session.EnemyRemoved += OnEnemyRemoved;
        RefreshHud();
    }

    public void Start() => _loop.Start();
    public void Stop() => _loop.Stop();

    private void OnTick(double dt)
    {
        if (IsPaused)
            return;

        dt = Math.Min(dt, MaxDeltaTime) * Speed;
        ElapsedTime += dt;

        _session.Update(dt);
        RefreshHud();
        RefreshEnemies();

        if (_session.IsGameOver)
            EndGame();
    }

    private void EndGame()
    {
        _loop.Stop();
        GameOverTitle = _session.IsVictory ? "Victoire !"
            : _session.IsEndless ? $"Tu as tenu {_session.WavesCompleted} vague(s) !"
            : "Défaite...";
        IsGameOver = true;
    }

    [RelayCommand(CanExecute = nameof(CanSaveScore))]
    private void SaveScore()
    {
        try
        {
            var highScores = new HighScores(_scoreRepository);
            highScores.Record(PlayerName, _session, DateTime.Now);
            IsScoreSaved = true;
            SaveMessage = "Score enregistré.";
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            SaveMessage = $"Impossible d'enregistrer le score : {ex.Message}";
        }
    }

    private bool CanSaveScore() => IsGameOver && !IsScoreSaved;

    private void OnEnemySpawned(Enemy enemy)
    {
        var view = new EnemyViewModel(enemy, TileSize);
        _enemyViews[enemy] = view;
        Enemies.Add(view);
    }

    private void OnEnemyRemoved(Enemy enemy)
    {
        if (_enemyViews.Remove(enemy, out EnemyViewModel? view))
            Enemies.Remove(view);
    }

    private void RefreshEnemies()
    {
        foreach (EnemyViewModel enemy in Enemies)
            enemy.Refresh(TileSize);
    }

    [RelayCommand]
    private void BackToMenu()
    {
        _messenger.Send(new NavigationMessage(new MenuViewModel(_messenger)));
    }

    [RelayCommand]
    private void SelectTile(TileViewModel tile)
    {
        if (SelectedTile != null)
            SelectedTile.IsSelected = false;

        tile.IsSelected = true;
        SelectedTile = tile;
    }

    [RelayCommand(CanExecute = nameof(CanStartWave))]
    private void StartWave()
    {
        _session.StartWave();
        RefreshHud();
    }

    private bool CanStartWave() => _session.CanStartWave;

    private void RefreshHud()
    {
        Gold = _session.Player.Gold;
        BaseHealth = _session.Player.BaseHealth;
        WaveNumber = _session.WaveNumber;
        Score = _session.Score;

        StartWaveCommand.NotifyCanExecuteChanged();
        BuildCommand.NotifyCanExecuteChanged();
        UpgradeCommand.NotifyCanExecuteChanged();
        SellCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand]
    private void TogglePause() => IsPaused = !IsPaused;

    [RelayCommand]
    private void ToggleSpeed() => Speed = Speed == 1 ? 2 : 1;

    [RelayCommand(CanExecute = nameof(CanBuild))]
    private void Build()
    {
        if (SelectedTile == null || SelectedTowerChoice == null)
            return;

        _session.BuildTower(SelectedTile.X, SelectedTile.Y, SelectedTowerChoice.Name);
        SelectedTile.TowerName = SelectedTowerChoice.Name;
        SelectedTile.TargetingName = TargetingOptions.Default.Name;
        UpdateSelectedTower();
        RefreshHud();
    }

    private bool CanBuild()
        => SelectedTile != null
           && SelectedTowerChoice != null
           && _session.CanBuildTower(SelectedTile.X, SelectedTile.Y, SelectedTowerChoice.Name);

    [RelayCommand(CanExecute = nameof(CanUpgrade))]
    private void Upgrade()
    {
        if (SelectedTower == null)
            return;

        _session.UpgradeTower(SelectedTower.Model);
        SelectedTower.Refresh(TileSize);
        RefreshHud();
    }

    private bool CanUpgrade() => SelectedTower != null && _session.CanUpgradeTower(SelectedTower.Model);

    [RelayCommand(CanExecute = nameof(CanSell))]
    private void Sell()
    {
        if (SelectedTower == null || SelectedTile == null)
            return;

        _session.SellTower(SelectedTower.Model);
        SelectedTile.TowerName = null;
        UpdateSelectedTower();
        RefreshHud();
    }

    private bool CanSell() => SelectedTower != null && !_session.IsGameOver;

    partial void OnSelectedTileChanged(TileViewModel? value) => UpdateSelectedTower();

    private void UpdateSelectedTower()
    {
        TileViewModel? tile = SelectedTile;
        Tower? tower = tile?.TowerName == null ? null : _session.GetTowerAt(tile.X, tile.Y);

        if (tile?.TowerName == null || tower == null)
        {
            SelectedTower = null;
            return;
        }

        SelectedTower = new TowerViewModel(tower, tile.TowerName, TileSize);
        SelectedTargeting = tile.TargetingName;
    }

    partial void OnSelectedTargetingChanged(string? value)
    {
        TileViewModel? tile = SelectedTile;

        if (SelectedTower == null || tile == null || value == null
            || value == tile.TargetingName || _session.IsGameOver)
            return;

        TargetingOption option = TargetingOptions.All.First(o => o.Name == value);
        _session.SetTargeting(SelectedTower.Model, option.Create());
        tile.TargetingName = value;
    }

    private static List<TileViewModel> CreateTiles(GameMap map)
    {
        var tiles = new List<TileViewModel>();

        for (int y = 0; y < map.Hauteur; y++)
        {
            for (int x = 0; x < map.Largeur; x++)
            {
                tiles.Add(new TileViewModel(x, y, map));
            }
        }

        return tiles;
    }
}
