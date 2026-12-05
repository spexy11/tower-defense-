using CommunityToolkit.Mvvm.ComponentModel;
using TowerDefense.Core;
using TowerDefense.Core.Map;

namespace TowerDefense.App.ViewModels;


public partial class TileViewModel : ViewModelBase
{
    public int X { get; }
    public int Y { get; }

    // Vrai si case fait partie du chemin des ennemis
    public bool IsPath { get; }

    // Vrai si les ennemis apparaissent sur cette case.
    public bool IsSpawn { get; }

    // Vrai si c'est la base à défendre.
    public bool IsBase { get; }

    // tour possible ici
    public bool IsBuildable { get; }

    // textes panneau droite
    public string Name => $"Case ({X}, {Y})";
    public string Description { get; }

    // case cliquee -> bordure doree
    [ObservableProperty]
    private bool _isSelected;

    public TileViewModel(int x, int y, GameMap map)
    {
        X = x;
        Y = y;

        var position = new Position(x, y);
        IsPath = map.GetCase(x, y) == Case.chemin;
        IsSpawn = position == map.Spawn;
        IsBase = position == map.Base;
        IsBuildable = map.CanBuild(x, y);

        // spawn et base d'abord (aussi sur le chemin)
        if (IsSpawn) Description = "Point d'apparition des ennemis";
        else if (IsBase) Description = "Base à défendre";
        else if (IsPath) Description = "Chemin (non constructible)";
        else Description = "Constructible";
    }
}
