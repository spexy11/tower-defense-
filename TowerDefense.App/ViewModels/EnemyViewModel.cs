using CommunityToolkit.Mvvm.ComponentModel;
using TowerDefense.Core;

namespace TowerDefense.App.ViewModels;

// ennemi affiche sur le calque Canvas
public partial class EnemyViewModel : ViewModelBase
{
    // diametre en pixels
    public const double Size = 24;

    // coin haut gauche en pixels
    [ObservableProperty]
    private double _left;

    [ObservableProperty]
    private double _top;

    // vie restante entre 0 et 1
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HealthBarWidth))]
    private double _healthRatio = 1;

    public double HealthBarWidth => HealthRatio * Size;

    // position Core (en cases) -> pixels, centre sur la case
    public void MoveTo(Position position, double tileSize)
    {
        Left = (position.X + 0.5) * tileSize - Size / 2;
        Top = (position.Y + 0.5) * tileSize - Size / 2;
    }
}
