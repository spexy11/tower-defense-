using CommunityToolkit.Mvvm.ComponentModel;
using TowerDefense.Core;
using TowerDefense.Core.Map;

namespace TowerDefense.App.ViewModels;

public partial class TileViewModel : ViewModelBase
{
    public int X { get; }
    public int Y { get; }

    public bool IsPath { get; }

    public bool IsSpawn { get; }

    public bool IsBase { get; }

    public bool IsBuildable { get; }

    public string Name => $"Case ({X}, {Y})";
    public string Description { get; }

    [ObservableProperty]
    private bool _isSelected;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasTower))]
    [NotifyPropertyChangedFor(nameof(TowerInitial))]
    [NotifyPropertyChangedFor(nameof(CanHostTower))]
    private string? _towerName;

    public bool HasTower => TowerName != null;

    public string TowerInitial => TowerName is { Length: > 0 } ? TowerName[..1] : "";

    public bool CanHostTower => IsBuildable && !HasTower;

    public string TargetingName { get; set; } = "";

    public TileViewModel(int x, int y, GameMap map)
    {
        X = x;
        Y = y;

        var position = new Position(x, y);
        IsPath = map.GetCase(x, y) == Case.chemin;
        IsSpawn = position == map.Spawn;
        IsBase = position == map.Base;
        IsBuildable = map.CanBuild(x, y);

        if (IsSpawn) Description = "Point d'apparition des ennemis";
        else if (IsBase) Description = "Base à défendre";
        else if (IsPath) Description = "Chemin (non constructible)";
        else Description = "Constructible";
    }
}
