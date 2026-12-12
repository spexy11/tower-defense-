using TowerDefense.Core;
using TowerDefense.Core.Enemies;
using TowerDefense.Core.Game;
using TowerDefense.Core.Map;
using TowerDefense.Core.Waves;

namespace TowerDefense.Tests;

public class EndlessTests
{
    private static readonly List<WaveData> Vagues =
    [
        new WaveData { Groups = [new GroupData { Enemy = "gobelin", Count = 2, Interval = 1 }] },
        new WaveData { Groups = [new GroupData { Enemy = "gobelin", Count = 3, Interval = 1 }] }
    ];

    [Fact]
    public void EndlessWaves_BoucleEtMultiplieLesEnnemis()
    {
        var vagues = new EndlessWaves(Vagues);

        Assert.Null(vagues.TotalWaves);
        Assert.True(vagues.HasWave(1000));
        Assert.Equal(2, vagues.GetWave(1).Groups[0].Count);
        Assert.Equal(4, vagues.GetWave(3).Groups[0].Count);
        Assert.Equal(9, vagues.GetWave(6).Groups[0].Count);
        Assert.Equal(2, Vagues[0].Groups[0].Count);
    }

    [Fact]
    public void ModeSansFin_PasDeVictoire_OnContinueApresLaDerniereVague()
    {
        GameMap map = new GameMap(6, 3, [new Position(0, 0), new Position(5, 0)], "plaine");
        EnemyFactory factory = EnemyFactory.FromJson("""
            [ { "name": "gobelin", "maxHp": 1, "speed": 1, "reward": 5, "baseDamage": 1, "movement": "path" } ]
            """);
        var partie = new GameSession(map, factory, new EndlessWaves(Vagues), 100, 20);
        partie.BuildTower(1, 1, "Archer");

        for (int i = 0; i < 3; i++)
        {
            partie.StartWave();
            for (int t = 0; t < 200 && partie.IsWaveInProgress; t++)
                partie.Update(0.1);
        }

        Assert.True(partie.IsEndless);
        Assert.False(partie.IsVictory);
        Assert.Equal(3, partie.WavesCompleted);
        Assert.True(partie.CanStartWave);
    }
}
