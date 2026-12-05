using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using TowerDefense.App.Messages;
using TowerDefense.Core.Map;

namespace TowerDefense.App.ViewModels;

// Logique de l'écran de jeu : fait le lien entre le modèle (TowerDefense.Core) et GameView.
public partial class GameViewModel : ViewModelBase
{
    // pixels par case, meme valeur que style Border.tile
    public const double TileSize = 40;

    // valeurs provisoires en attendant le Core
    private const int StartingGold = 100;
    private const int StartingBaseHealth = 20;

    // dt max -> pas de saut si fenetre bloquee
    private const double MaxDeltaTime = 0.1;

    private readonly IMessenger _messenger;
    private readonly GameMap _map;
    private readonly GameLoop _loop = new();

    // Nom de map
    public string MapName => _map.Nom;

    // Dimensions grille
    public int Columns => _map.Largeur;
    public int Rows => _map.Hauteur;

    // taille calque ennemis
    public double MapPixelWidth => Columns * TileSize;
    public double MapPixelHeight => Rows * TileSize;

    // Toutes les cases de la carte(de haut en bas, gauche à droite)
    public IReadOnlyList<TileViewModel> Tiles { get; }

    // ennemis vivants, ajout / retrait pendant la partie
    public ObservableCollection<EnemyViewModel> Enemies { get; } = new();

    [ObservableProperty]
    private TileViewModel? _selectedTile;

    // ---- HUD ----

    [ObservableProperty]
    private int _gold = StartingGold;

    [ObservableProperty]
    private int _baseHealth = StartingBaseHealth;

    [ObservableProperty]
    private int _waveNumber;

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

    // ---- panneau actions ----

    // provisoire : liste fixe en attendant les types de tours du Core
    public IReadOnlyList<TowerChoiceViewModel> TowerChoices { get; } =
    [
        new TowerChoiceViewModel("Archer", 50, "Tir simple sur une cible"),
        new TowerChoiceViewModel("Canon", 80, "Dégâts de zone"),
        new TowerChoiceViewModel("Givre", 60, "Ralentit les ennemis")
    ];

    [ObservableProperty]
    private TowerChoiceViewModel? _selectedTowerChoice;

    // provisoire : remplace plus tard par les strategies de ciblage du Core
    public IReadOnlyList<string> TargetingOptions { get; } = ["Plus proche", "Plus faible", "Plus avancé"];

    [ObservableProperty]
    private string _selectedTargeting = "Plus proche";

    // aucune tour tant que le Core n'existe pas
    public bool HasSelectedTower => false;

    public GameViewModel(IMessenger messenger, GameMap map)
    {
        _messenger = messenger;
        _map = map;
        Tiles = CreateTiles(map);
        SelectedTowerChoice = TowerChoices[0];

        _loop.Tick += OnTick;
    }

    // appele par GameView (Loaded / Unloaded)
    public void Start() => _loop.Start();
    public void Stop() => _loop.Stop();

    private void OnTick(double dt)
    {
        if (IsPaused)
            return;

        dt = Math.Min(dt, MaxDeltaTime) * Speed;
        ElapsedTime += dt;

        // TODO Core : game.Update(dt) puis synchro Gold, BaseHealth, WaveNumber, Enemies
    }

    // Retour au menu principal.
    [RelayCommand]
    private void BackToMenu()
    {
        _messenger.Send(new NavigationMessage(new MenuViewModel(_messenger)));
    }

    // clic sur une case
    [RelayCommand]
    private void SelectTile(TileViewModel tile)
    {
        if (SelectedTile != null)
            SelectedTile.IsSelected = false;

        tile.IsSelected = true;
        SelectedTile = tile;
    }

    [RelayCommand]
    private void TogglePause() => IsPaused = !IsPaused;

    [RelayCommand]
    private void ToggleSpeed() => Speed = Speed == 1 ? 2 : 1;

    // ---- commandes en attente du Core (boutons desactives) ----

    [RelayCommand(CanExecute = nameof(IsCoreReady))]
    private void StartWave() { }

    [RelayCommand(CanExecute = nameof(IsCoreReady))]
    private void Build() { }

    [RelayCommand(CanExecute = nameof(IsCoreReady))]
    private void Upgrade() { }

    [RelayCommand(CanExecute = nameof(IsCoreReady))]
    private void Sell() { }

    private bool IsCoreReady() => false;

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
