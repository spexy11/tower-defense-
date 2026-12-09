using TowerDefense.Core;
using TowerDefense.Core.Enemies;
using TowerDefense.Core.Game;
using TowerDefense.Core.Map;
using TowerDefense.Core.Scores;
using TowerDefense.Core.Waves;

namespace TowerDefense.Tests;

public class ScoreTests
{
    private class FauxDepot : IScoreRepository
    {
        public List<ScoreEntry> Contenu { get; } = new();
        public int NombreDeSauvegardes { get; private set; }

        public IReadOnlyList<ScoreEntry> LoadAll() => Contenu;

        public void SaveAll(IReadOnlyList<ScoreEntry> scores)
        {
            NombreDeSauvegardes++;
            Contenu.Clear();
            Contenu.AddRange(scores);
        }
    }

    private const string Ennemis = """
        [ { "name": "gobelin", "maxHp": 10, "speed": 1, "reward": 5, "baseDamage": 2, "movement": "path" } ]
        """;

    private static GameSession PartieGagnee()
    {
        GameMap map = new GameMap(6, 3, [new Position(0, 0), new Position(5, 0)], "plaine");
        EnemyFactory factory = EnemyFactory.FromJson(Ennemis);
        List<WaveData> vagues = [new WaveData { Groups = [new GroupData { Enemy = "gobelin", Count = 1, Interval = 1 }] }];
        var partie = new GameSession(map, factory, vagues, 100, 20);

        partie.BuildTower(1, 1, "Archer");
        partie.StartWave();
        partie.Update(0.5);
        return partie;
    }

    private static ScoreEntry Entree(string nom, int score, int jour)
        => new(nom, score, "plaine", 1, false, new DateTime(2026, 12, jour));

    [Fact]
    public void Score_PartieGagnee()
    {
        GameSession partie = PartieGagnee();

        Assert.True(partie.IsVictory);
        Assert.Equal(1, partie.EnemiesKilled);
        Assert.Equal(1, partie.WavesCompleted);
        Assert.Equal(10 + 100 + 500 + 20 * 20, partie.Score);
    }

    [Fact]
    public void Score_PartiePerdue_SansBonus()
    {
        GameMap map = new GameMap(6, 3, [new Position(0, 0), new Position(5, 0)], "plaine");
        EnemyFactory factory = EnemyFactory.FromJson(Ennemis);
        List<WaveData> vagues = [new WaveData { Groups = [new GroupData { Enemy = "gobelin", Count = 1, Interval = 1 }] }];
        var partie = new GameSession(map, factory, vagues, 100, 2);

        partie.StartWave();
        partie.Update(0);
        partie.Update(5);

        Assert.True(partie.IsDefeat);
        Assert.Equal(0, partie.WavesCompleted);
        Assert.Equal(0, partie.Score);
    }

    [Fact]
    public void HighScores_TrieDuMeilleurAuMoinsBon()
    {
        var depot = new FauxDepot();
        depot.Contenu.AddRange([Entree("Ana", 300, 1), Entree("Bob", 900, 2), Entree("Cyd", 500, 3)]);

        var highScores = new HighScores(depot);

        Assert.Equal(["Bob", "Cyd", "Ana"], highScores.Top.Select(s => s.PlayerName));
    }

    [Fact]
    public void Record_AjouteLaPartieEtSauvegarde()
    {
        var depot = new FauxDepot();
        var highScores = new HighScores(depot);

        ScoreEntry entree = highScores.Record("  Ilyes ", PartieGagnee(), new DateTime(2026, 12, 8));

        Assert.Equal("Ilyes", entree.PlayerName);
        Assert.Equal("plaine", entree.MapName);
        Assert.True(entree.Victory);
        Assert.Equal(1, depot.NombreDeSauvegardes);
        Assert.Single(depot.Contenu);
    }

    [Fact]
    public void Record_NeGardeQueLesMeilleurs()
    {
        var depot = new FauxDepot();
        depot.Contenu.AddRange([Entree("Ana", 300, 1), Entree("Bob", 200, 2)]);
        var highScores = new HighScores(depot, maxEntries: 2);

        Assert.True(highScores.WouldEnter(1010));
        Assert.False(highScores.WouldEnter(100));

        highScores.Record("Cyd", PartieGagnee(), new DateTime(2026, 12, 8));

        Assert.Equal(["Cyd", "Ana"], highScores.Top.Select(s => s.PlayerName));
    }

    [Fact]
    public void Record_PartieEnCours_Refuse()
    {
        var highScores = new HighScores(new FauxDepot());
        GameMap map = new GameMap(6, 3, [new Position(0, 0), new Position(5, 0)], "plaine");
        List<WaveData> vagues = [new WaveData { Groups = [new GroupData { Enemy = "gobelin", Count = 1, Interval = 1 }] }];
        var enCours = new GameSession(map, EnemyFactory.FromJson(Ennemis), vagues, 100, 20);

        Assert.Throws<InvalidOperationException>(() => highScores.Record("Ana", enCours, DateTime.Now));
    }

    [Fact]
    public void JsonScoreRepository_SauvegardeEtRelit()
    {
        string chemin = Path.Combine(Path.GetTempPath(), $"scores-{Guid.NewGuid()}", "scores.json");
        var depot = new JsonScoreRepository(chemin);

        try
        {
            Assert.Empty(depot.LoadAll());

            depot.SaveAll([Entree("Ana", 300, 1), Entree("Bob", 900, 2)]);
            IReadOnlyList<ScoreEntry> relus = new JsonScoreRepository(chemin).LoadAll();

            Assert.Equal(2, relus.Count);
            Assert.Equal(Entree("Bob", 900, 2), relus[1]);
        }
        finally
        {
            Directory.Delete(Path.GetDirectoryName(chemin)!, recursive: true);
        }
    }
}
