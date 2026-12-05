using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using TowerDefense.App.Messages;
using TowerDefense.Core.Map;
using System.Collections.Generic;

namespace TowerDefense.App.ViewModels;

// Logique de l'écran de jeu : fait le lien entre le modèle (TowerDefense.Core) et GameView.
public partial class GameViewModel : ViewModelBase
{
        private readonly IMessenger _messenger;
    private readonly GameMap _map;

    // Nom de map
    public string MapName => _map.Nom;
    
    // Dimensions grille
    public int Columns => _map.Largeur;
    public int Rows => _map.Hauteur;

    // Toutes les cases de la carte(de haut en bas, gauche à droite)
    public IReadOnlyList<TileViewModel> Tiles { get; }

    public GameViewModel(IMessenger messenger, GameMap map)
    {
        _messenger = messenger;
        _map = map;
        Tiles = CreateTiles(map);
    }

    // Retour au menu principal.
    [RelayCommand]
    private void BackToMenu()
    {
        _messenger.Send(new NavigationMessage(new MenuViewModel(_messenger)));
    }
    
   
    private static List<TileViewModel> CreateTiles(GameMap map)
    {
        var tiles = new List<TileViewModel>();

        for (int y = 0; y < map.Hauteur; y++)
        {
            for (int x = 0; x < map.Largeur; x++)
            {
                tiles.Add(new TileViewModel(x, y, map.GetCase(x, y)));
            }
        }

        return tiles;
    }
}