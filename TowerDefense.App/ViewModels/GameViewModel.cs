using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using TowerDefense.App.Messages;

namespace TowerDefense.App.ViewModels;

// Logique de l'écran de jeu : fait le lien entre le modèle (TowerDefense.Core) et GameView.
public partial class GameViewModel : ViewModelBase
{
    private readonly IMessenger _messenger;

    public GameViewModel(IMessenger messenger)
    {
        _messenger = messenger;
    }

    // Retour au menu principal.
    [RelayCommand]
    private void BackToMenu()
    {
        _messenger.Send(new NavigationMessage(new MenuViewModel(_messenger)));
    }
}