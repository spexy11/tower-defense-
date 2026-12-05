using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using TowerDefense.App.Messages;
using TowerDefense.Core.Map;

namespace TowerDefense.App.ViewModels;

// Logique de l'écran de menu principal.
public partial class MenuViewModel : ViewModelBase
{
    private readonly IMessenger _messenger;

    // Chemin du fichier des cartes, à côté de l'exécutable (copié grâce au .csproj).
    private static readonly string MapsFile =
        Path.Combine(AppContext.BaseDirectory, "Data", "maps.json");

    public string Title => "Tower Defense";

    // toutes les cartes du json
    public IReadOnlyList<MapChoiceViewModel> Maps { get; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartGameCommand))]
    private MapChoiceViewModel? _selectedMap;

    // null si chargement ok
    public string? ErrorMessage { get; }
    public bool HasError => ErrorMessage != null;

    public MenuViewModel(IMessenger messenger)
    {
        _messenger = messenger;

        try
        {
            Maps = MapLoader.LoadAllFromFile(MapsFile)
                .Select(map => new MapChoiceViewModel(map))
                .ToList();

            SelectedMap = Maps[0];
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or JsonException)
        {
            // fichier absent ou carte invalide -> message, pas de crash
            Maps = [];
            ErrorMessage = $"Impossible de charger les cartes : {ex.Message}";
        }
    }

    // Lance une nouvelle partie sur la carte choisie
    [RelayCommand(CanExecute = nameof(CanStartGame))]
    private void StartGame()
    {
        if (SelectedMap == null)
            return;

        _messenger.Send(new NavigationMessage(new GameViewModel(_messenger, SelectedMap.Map)));
    }

    private bool CanStartGame() => SelectedMap != null;
}
