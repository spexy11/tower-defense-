using TowerDefense.Core;
using TowerDefense.Core.Enemies;
using TowerDefense.Core.Game;
using TowerDefense.Core.Map;
using TowerDefense.Core.Waves;

namespace TowerDefense.Tests;

public class GameSessionTests
{

    private const string Ennemis = """
        [ { "name": "gobelin", "maxHp": 10, "speed": 1, "reward": 5, "baseDamage": 2, "movement": "path" } ]
        """;


    private GameSession CreerPartie(int nbVagues = 1, int vieBase = 20)
    {
        GameMap map = new GameMap(5, 1, [new Position(0, 0), new Position(4, 0)], "map_test");
        EnemyFactory factory = EnemyFactory.FromJson(Ennemis);

        var vagues = new List<WaveData>();
        for (int i = 0; i < nbVagues; i++)
            vagues.Add(new WaveData { Groups = [new GroupData { Enemy = "gobelin", Count = 1, Interval = 1 }] });

        return new GameSession(map, factory, vagues, 100, vieBase);
    }

    [Fact]
    public void Debut_AucunEnnemi_EtVagueLancable()
    {
        GameSession partie = CreerPartie();

        partie.Update(5);

        Assert.Empty(partie.Enemies);
        Assert.Equal(0, partie.WaveNumber);
        Assert.True(partie.CanStartWave);
    }

    [Fact]
    public void StartWave_FaitApparaitreLEnnemiSurLeSpawn()
    {
        GameSession partie = CreerPartie();
        Enemy? apparu = null;
        partie.EnemySpawned += e => apparu = e;

        partie.StartWave();
        partie.Update(0);

        Assert.Equal(1, partie.WaveNumber);
        Assert.Single(partie.Enemies);
        Assert.Equal(new Position(0, 0), partie.Enemies[0].Position);
        Assert.Same(partie.Enemies[0], apparu); // l'événement a prévenu l'App
    }

    [Fact]
    public void PendantUneVague_OnNePeutPasEnLancerUneAutre()
    {
        GameSession partie = CreerPartie(nbVagues: 2);
        partie.StartWave();
        partie.Update(0);

        Assert.False(partie.CanStartWave);
        Assert.Throws<InvalidOperationException>(() => partie.StartWave());
    }

    [Fact]
    public void EnnemiArriveALaBase_RetireDeLaVieEtDisparait()
    {
        GameSession partie = CreerPartie();
        partie.StartWave();
        partie.Update(0);

        partie.Update(4); // 4 cases parcourues : il est à la base

        Assert.Empty(partie.Enemies);
        Assert.Equal(18, partie.Player.BaseHealth); // 20 - 2
    }

    [Fact]
    public void EnnemiTue_RapporteDeLOr()
    {
        GameSession partie = CreerPartie();
        partie.StartWave();
        partie.Update(0);

        partie.Enemies[0].TakeDamage(100); // en attendant les tours
        partie.Update(0.1);

        Assert.Empty(partie.Enemies);
        Assert.Equal(105, partie.Player.Gold);      // 100 + 5
        Assert.Equal(20, partie.Player.BaseHealth); // la base n'a rien perdu
    }

    [Fact]
    public void EnnemiTueEnArrivant_RapporteDeLOrSansBlesserLaBase()
    {
        GameSession partie = CreerPartie();
        partie.StartWave();
        partie.Update(0);
        partie.Enemies[0].TakeDamage(100);

        partie.Update(4);

        Assert.Equal(105, partie.Player.Gold);
        Assert.Equal(20, partie.Player.BaseHealth);
    }

    [Fact]
    public void ToutesLesVaguesFinies_Victoire()
    {
        GameSession partie = CreerPartie(nbVagues: 1);
        partie.StartWave();
        partie.Update(0);
        partie.Update(4);

        Assert.True(partie.IsVictory);
        Assert.False(partie.CanStartWave);
    }

    [Fact]
    public void BaseDetruite_DefaiteEtLaPartieSArrete()
    {
        GameSession partie = CreerPartie(nbVagues: 2, vieBase: 2);
        partie.StartWave();
        partie.Update(0);
        partie.Update(4);

        Assert.True(partie.IsDefeat);
        Assert.False(partie.IsVictory);
        Assert.False(partie.CanStartWave);
    }
}
