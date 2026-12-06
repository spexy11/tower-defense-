using TowerDefense.Core;
using TowerDefense.Core.Enemies;
using TowerDefense.Core.Map;

namespace TowerDefense.Tests;

public class EnemyFactoryTests
{
    private const string JsonDeTest = """
        [
          { "name": "gobelin", "maxHp": 20, "speed": 3, "resistance": 0,   "reward": 5,  "baseDamage": 1, "movement": "path" },
          { "name": "golem",   "maxHp": 80, "speed": 1, "resistance": 0.5, "reward": 15, "baseDamage": 3, "movement": "path" },
          { "name": "dragon",  "maxHp": 40, "speed": 2, "resistance": 0.2, "reward": 20, "baseDamage": 2, "movement": "flying" }
        ]
        """;

    // Chemin (0,0) -> (4,0) -> (4,3) : 7 cases à pied, 5 en ligne droite.
    private GameMap CreerMapDeTest()
    {
        List<Position> chemin = [new Position(0, 0), new Position(4, 0), new Position(4, 3)];
        return new GameMap(6, 5, chemin, "map_test");
    }

    [Fact]
    public void FromJson_ChargeLesTroisTypes()
    {
        EnemyFactory factory = EnemyFactory.FromJson(JsonDeTest);

        Assert.Equal(3, factory.TypeNames.Count);
    }

    [Fact]
    public void Create_DonneLesBonnesValeurs()
    {
        EnemyFactory factory = EnemyFactory.FromJson(JsonDeTest);

        Enemy golem = factory.Create("golem", CreerMapDeTest());

        Assert.Equal(80, golem.MaxHp);
        Assert.Equal(1, golem.Speed);
        Assert.Equal(0.5, golem.Resistance);
        Assert.Equal(15, golem.Reward);
        Assert.Equal(3, golem.BaseDamage);
        Assert.Equal(new Position(0, 0), golem.Position); // posé sur le spawn
    }

    [Fact]
    public void Create_Dragon_Vole()
    {
        EnemyFactory factory = EnemyFactory.FromJson(JsonDeTest);
        Enemy dragon = factory.Create("dragon", CreerMapDeTest());

        dragon.Update(2.5); // vitesse 2 -> 5 cases : assez en ligne droite, pas par le chemin

        Assert.True(dragon.HasReachedBase);
    }

    [Fact]
    public void Create_TypeInconnu_LanceUneException()
    {
        EnemyFactory factory = EnemyFactory.FromJson(JsonDeTest);

        Assert.Throws<ArgumentException>(() => factory.Create("licorne", CreerMapDeTest()));
    }

    [Fact]
    public void FromJson_MouvementInconnu_RefuseDesLeChargement()
    {
        string json = """[ { "name": "fantome", "maxHp": 10, "speed": 1, "movement": "teleport" } ]""";

        Assert.Throws<InvalidDataException>(() => EnemyFactory.FromJson(json));
    }

    [Fact]
    public void FromJson_NomEnDouble_Refuse()
    {
        string json = """
            [ { "name": "golem", "maxHp": 10, "speed": 1, "movement": "path" },
              { "name": "golem", "maxHp": 20, "speed": 1, "movement": "path" } ]
            """;

        Assert.Throws<InvalidDataException>(() => EnemyFactory.FromJson(json));
    }

    [Fact]
    public void FichierDuJeu_EstValide()
    {
        // Vérifie le vrai fichier du jeu, pour qu'une faute de frappe soit vue par les tests.
        string chemin = Path.Combine(TrouverRacine(), "TowerDefense.App", "Data", "enemies.json");

        EnemyFactory factory = EnemyFactory.FromFile(chemin);

        Assert.Contains("dragon", factory.TypeNames);
    }

    private static string TrouverRacine()
    {
        DirectoryInfo? dossier = new(AppContext.BaseDirectory);
        while (dossier != null && !File.Exists(Path.Combine(dossier.FullName, "TowerDefense.slnx")))
            dossier = dossier.Parent;
        return dossier?.FullName ?? throw new DirectoryNotFoundException("Racine de la solution introuvable.");
    }
}
