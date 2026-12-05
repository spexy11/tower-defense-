using TowerDefense.Core.Map;

namespace TowerDefense.App.ViewModels;


public class TileViewModel : ViewModelBase
{
    public int X { get; }
    public int Y { get; }

    // Vrai si case fait partie du chemin des ennemis
    public bool IsPath { get; }

    public TileViewModel(int x, int y, Case type)
    {
        X = x;
        Y = y;
        IsPath = type == Case.chemin;
    }
}