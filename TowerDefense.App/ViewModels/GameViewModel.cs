using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using TowerDefense.App.Messages;
using TowerDefense.Core.Map;

namespace TowerDefense.App.ViewModels;

// Logique de l'écran de jeu : fait le lien entre le modèle (TowerDefense.Core) et GameView.
public partial class GameViewModel : ViewModelBase
{
        private readonly IMessenger _messenger;
    private readonly GameMap _map;

    // Nom de la carte, affiché en haut de l'écran.
    public string MapName => _map.Nom;

    public GameViewModel(IMessenger messenger, GameMap map)
    {
        _messenger = messenger;
        _map = map;
    }

    // Retour au menu principal.
    [RelayCommand]
    private void BackToMenu()
    {
        _messenger.Send(new NavigationMessage(new MenuViewModel(_messenger)));
    }
}