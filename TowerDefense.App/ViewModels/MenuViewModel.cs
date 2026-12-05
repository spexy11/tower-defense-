using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Input;
using TowerDefense.App.Messages;
using System;
using System.IO;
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

    public MenuViewModel(IMessenger messenger)
    {
        _messenger = messenger;
    }
        // Lance une nouvelle partie : demande à la fenêtre d'afficher l'écran de jeu.
    [RelayCommand]
    private void StartGame()
    {
        GameMap map = MapLoader.LoadAllFromFile(MapsFile)[0];
        _messenger.Send(new NavigationMessage(new GameViewModel(_messenger, map)));
    }
}