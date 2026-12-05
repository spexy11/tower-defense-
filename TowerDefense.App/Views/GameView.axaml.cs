using Avalonia.Controls;
using Avalonia.Interactivity;
using TowerDefense.App.ViewModels;

namespace TowerDefense.App.Views;

public partial class GameView : UserControl
{
    public GameView()
    {
        InitializeComponent();
    }

    // ecran affiche -> demarre la boucle
    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        (DataContext as GameViewModel)?.Start();
    }

    // ecran quitte -> stoppe la boucle
    protected override void OnUnloaded(RoutedEventArgs e)
    {
        base.OnUnloaded(e);
        (DataContext as GameViewModel)?.Stop();
    }
}
