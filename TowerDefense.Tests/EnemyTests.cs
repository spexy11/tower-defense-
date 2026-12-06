using TowerDefense.Core;
using TowerDefense.Core.Enemies;
using TowerDefense.Core.Enemies.Movement;

namespace TowerDefense.Tests;

public class EnemyTests
{
    // 10 PV, 5 or de récompense, 1 dégât à la base. Résistance 0 sauf si on la précise.
    private Enemy CreerEnemyDeTest(double vitesse, double resistance = 0)
    {
        List<Position> chemin =
        [
            new Position(0, 0),
            new Position(4, 0),
            new Position(4, 3)
        ];

        return new Enemy("gobelin", 10, vitesse, resistance, 5, 1, chemin[0], new PathMovement(chemin));
    }

    [Fact]
    public void NouvelEnemy_EstSurLeSpawn()
    {
        Enemy enemy = CreerEnemyDeTest(2);

        Assert.Equal(new Position(0, 0), enemy.Position);
        Assert.False(enemy.HasReachedBase);
    }

    [Fact]
    public void Update_AvanceDeVitesseFoisDt()
    {
        Enemy enemy = CreerEnemyDeTest(2);

        enemy.Update(0.5);

        Assert.Equal(new Position(1, 0), enemy.Position);
    }

    [Fact]
    public void Update_PrendLeVirageSansDepasser()
    {
        Enemy enemy = CreerEnemyDeTest(2);

        enemy.Update(2.5);

        Assert.Equal(new Position(4, 1), enemy.Position);
        Assert.False(enemy.HasReachedBase);
    }

    [Fact]
    public void Update_ArriveALaBase()
    {
        Enemy enemy = CreerEnemyDeTest(2);

        enemy.Update(10);

        Assert.Equal(new Position(4, 3), enemy.Position);
        Assert.True(enemy.HasReachedBase);
    }

    [Fact]
    public void Volant_CoupeEnDiagonale()
    {
        // Le chemin ferait 4 + 3 = 7 cases ; la ligne droite (0,0) -> (4,3) n'en fait que 5.
        Enemy dragon = new Enemy("dragon", 10, 2, 0, 20, 2, new Position(0, 0), new FlyingMovement(new Position(4, 3)));

        dragon.Update(1.25); // 2,5 cases = la moitié de la diagonale

        Assert.Equal(new Position(2, 1.5), dragon.Position);
        Assert.False(dragon.HasReachedBase);
    }

    [Fact]
    public void Volant_ArriveAvantLeMarcheur()
    {
        Enemy dragon = new Enemy("dragon", 10, 2, 0, 20, 2, new Position(0, 0), new FlyingMovement(new Position(4, 3)));
        Enemy gobelin = CreerEnemyDeTest(2);

        dragon.Update(2.5);  // 5 cases : assez pour la diagonale
        gobelin.Update(2.5); // 5 cases : pas assez pour les 7 du chemin

        Assert.True(dragon.HasReachedBase);
        Assert.Equal(new Position(4, 3), dragon.Position);
        Assert.False(gobelin.HasReachedBase);
    }

    [Fact]
    public void TakeDamage_RetireDesPv()
    {
        Enemy enemy = CreerEnemyDeTest(2); // 10 PV

        enemy.TakeDamage(3);

        Assert.Equal(7, enemy.Hp);
        Assert.False(enemy.IsDead);
    }

    [Fact]
    public void TakeDamage_TropDeDegats_PvAZeroEtMort()
    {
        Enemy enemy = CreerEnemyDeTest(2); // 10 PV

        enemy.TakeDamage(25);

        Assert.Equal(0, enemy.Hp);
        Assert.True(enemy.IsDead);
    }

    [Fact]
    public void TakeDamage_Negatif_LanceUneException()
    {
        Enemy enemy = CreerEnemyDeTest(2);

        Assert.Throws<ArgumentOutOfRangeException>(() => enemy.TakeDamage(-5));
    }

    [Fact]
    public void TakeDamage_AvecResistance_ArrondiAuDessus()
    {
        Enemy golem = CreerEnemyDeTest(1, resistance: 0.5); // 10 PV, 50 % de résistance

        golem.TakeDamage(7); // 7 × 0,5 = 3,5 → arrondi au-dessus = 4

        Assert.Equal(6, golem.Hp);
    }

    [Fact]
    public void ResistanceInvalide_LanceUneException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreerEnemyDeTest(1, resistance: 1.5));
    }
}
