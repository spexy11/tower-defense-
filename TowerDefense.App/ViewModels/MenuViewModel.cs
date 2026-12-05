using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Input;
using TowerDefense.App.Messages;

namespace TowerDefense.App.ViewModels;

// Logique de l'écran de menu principal.
public partial class MenuViewModel : ViewModelBase
{
    private readonly IMessenger _messenger;

    public string Title => "Tower Defense";

    public MenuViewModel(IMessenger messenger)
    {
        _messenger = messenger;
    }
        // Lance une nouvelle partie : demande à la fenêtre d'afficher l'écran de jeu.
    [RelayCommand]
    private void StartGame()
    {
        _messenger.Send(new NavigationMessage(new GameViewModel(_messenger)));
    }
}