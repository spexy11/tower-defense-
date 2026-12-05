using TowerDefense.Core.Map;

namespace TowerDefense.App.ViewModels;

// carte proposee dans le menu
public class MapChoiceViewModel : ViewModelBase
{
    public GameMap Map { get; }

    public string Name => Map.Nom;
    public string Size => $"{Map.Largeur} x {Map.Hauteur}";

    public MapChoiceViewModel(GameMap map)
    {
        Map = map;
    }
}
