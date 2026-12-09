using CommunityToolkit.Mvvm.ComponentModel;
using TowerDefense.Core.Enemies;

namespace TowerDefense.App.ViewModels;

public partial class EnemyViewModel : ViewModelBase
{
    public const double Size = 24;

    public Enemy Model { get; }

    public string TypeName => Model.Name;

    [ObservableProperty]
    private double _left;

    [ObservableProperty]
    private double _top;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HealthBarWidth))]
    private double _healthRatio = 1;

    public double HealthBarWidth => HealthRatio * Size;

    [ObservableProperty]
    private bool _isSlowed;

    public EnemyViewModel(Enemy model, double tileSize)
    {
        Model = model;
        Refresh(tileSize);
    }

    public void Refresh(double tileSize)
    {
        Left = (Model.Position.X + 0.5) * tileSize - Size / 2;
        Top = (Model.Position.Y + 0.5) * tileSize - Size / 2;
        HealthRatio = (double)Model.Hp / Model.MaxHp;
        IsSlowed = Model.IsSlowed;
    }
}