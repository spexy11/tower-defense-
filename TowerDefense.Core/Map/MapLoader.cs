using System.Text.Json;

namespace TowerDefense.Core.Map;

public static class MapLoader
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static List<GameMap> LoadAllFromFile(string chemin)
    {
        string json = File.ReadAllText(chemin);
        return LoadAll(json);
    }
    public static List<GameMap> LoadAll(string json)
    {
        List<MapData>? donnees = JsonSerializer.Deserialize<List<MapData>>(json, Options);

        if (donnees == null || donnees.Count == 0)
            throw new InvalidDataException("Le fichier de cartes ne contient aucune carte.");
        var cartes = new List<GameMap>();

        for (int i = 0; i < donnees.Count; i++)
        {
            MapData data = donnees[i];

            var points = new List<Position>();
            foreach (PointData p in data.Waypoints)
            {
                points.Add(new Position(p.X, p.Y));
            }

            try
            {
                cartes.Add(new GameMap(data.Largeur, data.Hauteur, points, data.Nom));
            }
            catch (ArgumentException ex)
            {
                throw new InvalidDataException($"Carte {i + 1} « {data.Nom} » : {ex.Message}", ex);
            }
        }

        return cartes;
    }
}