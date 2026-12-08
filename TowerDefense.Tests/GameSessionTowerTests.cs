using TowerDefense.Core;
using TowerDefense.Core.Enemies;
using TowerDefense.Core.Game;
using TowerDefense.Core.Map;
using TowerDefense.Core.Towers;
using TowerDefense.Core.Towers.Targeting;
using TowerDefense.Core.Waves;

namespace TowerDefense.Tests;

public class GameSessionTowerTests
{
    private const string Ennemis = """
        [ { "name": "gobelin", "maxHp": 10, "speed": 1, "reward": 5, "baseDamage": 2, "movement": "path" } ]
        """;

    private GameSession CreerPartie(int or = 100)
    {
        GameMap map = new GameMap(6, 3, [new Position(0, 0), new Position(5, 0)], "map_test");
        EnemyFactory factory = EnemyFactory.FromJson(Ennemis);
        List<WaveData> vagues = [new WaveData { Groups = [new GroupData { Enemy = "gobelin", Count = 1, Interval = 1 }] }];
        return new GameSession(map, factory, vagues, or, 20);
    }

    [Fact]
    public void BuildTower_PoseLaTourEtPaye()
    {
        GameSession partie = CreerPartie();
        Tower? construite = null;
        partie.TowerBuilt += t => construite = t;

        Tower tour = partie.BuildTower(2, 1, "Archer");

        Assert.Equal(50, partie.Player.Gold);
        Assert.Same(tour, partie.GetTowerAt(2, 1));
        Assert.Same(tour, construite);
        Assert.IsType<NearestTarget>(tour.Targeting);
    }

    [Fact]
    public void BuildTower_SurLeChemin_Refuse()
    {
        GameSession partie = CreerPartie();

        Assert.False(partie.CanBuildTower(2, 0, "Archer"));
        Assert.Throws<InvalidOperationException>(() => partie.BuildTower(2, 0, "Archer"));
        Assert.Equal(100, partie.Player.Gold);
    }

    [Fact]
    public void BuildTower_CaseDejaOccupee_Refuse()
    {
        GameSession partie = CreerPartie();
        partie.BuildTower(2, 1, "Archer");

        Assert.False(partie.CanBuildTower(2, 1, "Archer"));
        Assert.Throws<InvalidOperationException>(() => partie.BuildTower(2, 1, "Archer"));
        Assert.Equal(50, partie.Player.Gold);
    }

    [Fact]
    public void BuildTower_PasAssezDOr_Refuse()
    {
        GameSession partie = CreerPartie(or: 40);

        Assert.False(partie.CanBuildTower(2, 1, "Archer"));
        Assert.Throws<InvalidOperationException>(() => partie.BuildTower(2, 1, "Archer"));
        Assert.Empty(partie.BuiltTowers);
    }

    [Fact]
    public void UpgradeTower_PayeEtAmeliore()
    {
        GameSession partie = CreerPartie();
        Tower tour = partie.BuildTower(2, 1, "Archer");

        partie.UpgradeTower(tour);

        Assert.Equal(2, tour.Level);
        Assert.Equal(100 - 50 - 37, partie.Player.Gold);
    }

    [Fact]
    public void SellTower_RembourseEtLibereLaCase()
    {
        GameSession partie = CreerPartie();
        Tower tour = partie.BuildTower(2, 1, "Archer");

        partie.SellTower(tour);

        Assert.Equal(50 + 35, partie.Player.Gold);
        Assert.Null(partie.GetTowerAt(2, 1));
        Assert.True(partie.CanBuildTower(2, 1, "Archer"));
    }

    [Fact]
    public void SetTargeting_ChangeLaStrategieEnCoursDePartie()
    {
        GameSession partie = CreerPartie();
        Tower tour = partie.BuildTower(2, 1, "Archer");

        partie.SetTargeting(tour, new WeakestTarget());

        Assert.IsType<WeakestTarget>(tour.Targeting);
    }

    [Fact]
    public void LesToursTirent_EtLesEnnemisTuesRapportentDeLOr()
    {
        GameSession partie = CreerPartie();
        partie.BuildTower(1, 1, "Archer");
        partie.StartWave();

        partie.Update(0.5);

        Assert.Empty(partie.Enemies);
        Assert.Equal(50 + 5, partie.Player.Gold);
        Assert.Equal(20, partie.Player.BaseHealth);
        Assert.True(partie.IsVictory);
    }
}
