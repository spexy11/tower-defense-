using TowerDefense.Core;
using TowerDefense.Core.Map;

namespace TowerDefense.Tests;

public class GameMapTests
{

    private GameMap CreerMapDeTest()
    {
        List<Position> chemin =
        [
            new Position(0, 1),
            new Position(3, 1),
            new Position(3, 3),
            new Position(5, 3)
        ];

        return new GameMap(6, 4, chemin, "map_test");
    }

    [Fact]
    public void CanBuild_SurUneCaseConstructible()
    {
        GameMap map = CreerMapDeTest();

        bool resultat = map.CanBuild(0, 0);

        Assert.True(resultat);
    }

    [Fact]
    public void CanBuild_SurLeChemin()
    {
        GameMap map = CreerMapDeTest();

        bool resultat = map.CanBuild(1, 1);

        Assert.False(resultat);
    }

    [Fact]
    public void CanBuild_ADroiteDeLaMap()
    {
        GameMap map = CreerMapDeTest();

        bool resultat = map.CanBuild(6, 0);

        Assert.False(resultat);
    }

    [Fact]
    public void CanBuild_AuDessusDeLaMap()
    {
        GameMap map = CreerMapDeTest();

        bool resultat = map.CanBuild(0, -1);

        Assert.False(resultat);
    }

    [Fact]
    public void GetCase()
    {
        GameMap map = CreerMapDeTest();

        Case resultat = map.GetCase(3, 2);

        Assert.Equal(Case.chemin, resultat);
    }
}
