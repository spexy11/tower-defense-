using TowerDefense.Core.Map;

namespace TowerDefense.Tests;

public class MapLoaderTests
{
    [Fact]
    public void LoadAll_CarteValide()
    {
        string json = """
            [ { "Nom": "Test", "Largeur": 6, "Hauteur": 4,
                "Waypoints": [ { "X": 0, "Y": 1 }, { "X": 5, "Y": 1 } ] } ]
            """;

        List<GameMap> cartes = MapLoader.LoadAll(json);

        Assert.Single(cartes);
        Assert.Equal("Test", cartes[0].Nom);
        Assert.Equal(6, cartes[0].Largeur);
    }

    [Fact]
    public void LoadAll_Diagonale_LeveException()
    {
        string json = """
            [ { "Nom": "Diag", "Largeur": 6, "Hauteur": 4,
                "Waypoints": [ { "X": 0, "Y": 1 }, { "X": 3, "Y": 3 } ] } ]
            """;

        var ex = Assert.Throws<InvalidDataException>(() => MapLoader.LoadAll(json));

        Assert.Contains("Diag", ex.Message);
    }
}