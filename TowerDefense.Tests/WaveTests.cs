using TowerDefense.Core.Enemies;
using TowerDefense.Core.Waves;

namespace TowerDefense.Tests;

public class WaveTests
{
    // 3 gobelins espacés d'1 s, puis 1 golem 2 s après.
    private Wave CreerVagueDeTest()
    {
        var data = new WaveData
        {
            Groups =
            [
                new GroupData { Enemy = "gobelin", Count = 3, Interval = 1.0 },
                new GroupData { Enemy = "golem",   Count = 1, Interval = 2.0 }
            ]
        };
        return new Wave(data);
    }

    [Fact]
    public void PremierEnnemi_ApparaitToutDeSuite()
    {
        Wave vague = CreerVagueDeTest();

        IReadOnlyList<string> apparus = vague.Update(0.016);

        Assert.Equal(["gobelin"], apparus);
    }

    [Fact]
    public void RienAvantLaFinDeLIntervalle()
    {
        Wave vague = CreerVagueDeTest();
        vague.Update(0.016); // 1er gobelin

        IReadOnlyList<string> apparus = vague.Update(0.5); // 0,5 s < 1 s

        Assert.Empty(apparus);
    }

    [Fact]
    public void GrosDt_FaitApparaitrePlusieursEnnemis()
    {
        Wave vague = CreerVagueDeTest();
        vague.Update(0); // 1er gobelin

        IReadOnlyList<string> apparus = vague.Update(2.5); // 2 intervalles d'1 s, reste 0,5 s

        Assert.Equal(["gobelin", "gobelin"], apparus);
    }

    [Fact]
    public void PasseAuGroupeSuivant_EtFinit()
    {
        Wave vague = CreerVagueDeTest();
        vague.Update(0);   // gobelin 1
        vague.Update(1);   // gobelin 2
        vague.Update(1);   // gobelin 3
        Assert.False(vague.IsFinishedSpawning);

        IReadOnlyList<string> apparus = vague.Update(2); // golem, 2 s plus tard

        Assert.Equal(["golem"], apparus);
        Assert.True(vague.IsFinishedSpawning);
        Assert.Equal(4, vague.TotalEnemies);
    }

    [Fact]
    public void Loader_EnnemiInconnu_Refuse()
    {
        string json = """[ { "groups": [ { "enemy": "licorne", "count": 2, "interval": 1 } ] } ]""";

        Assert.Throws<InvalidDataException>(() => WaveLoader.LoadAll(json, ["gobelin", "golem"]));
    }

    [Fact]
    public void Loader_NombreNul_Refuse()
    {
        string json = """[ { "groups": [ { "enemy": "gobelin", "count": 0, "interval": 1 } ] } ]""";

        Assert.Throws<InvalidDataException>(() => WaveLoader.LoadAll(json, ["gobelin"]));
    }

    [Fact]
    public void FichiersDuJeu_SontCoherents()
    {
        // Les vagues du jeu n'utilisent que des ennemis définis dans enemies.json.
        string data = Path.Combine(TrouverRacine(), "TowerDefense.App", "Data");
        EnemyFactory factory = EnemyFactory.FromFile(Path.Combine(data, "enemies.json"));

        List<WaveData> vagues = WaveLoader.LoadAllFromFile(Path.Combine(data, "waves.json"), factory.TypeNames);

        Assert.True(vagues.Count >= 3);
    }

    private static string TrouverRacine()
    {
        DirectoryInfo? dossier = new(AppContext.BaseDirectory);
        while (dossier != null && !File.Exists(Path.Combine(dossier.FullName, "TowerDefense.slnx")))
            dossier = dossier.Parent;
        return dossier?.FullName ?? throw new DirectoryNotFoundException("Racine de la solution introuvable.");
    }
}
