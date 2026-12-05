using TowerDefense.Core;
using TowerDefense.Core.Enemies;

namespace TowerDefense.Tests;

public class EnemyTests
{
    private Enemy CreerEnemyDeTest(double vitesse)
    {
        List<Position> chemin =
        [
            new Position(0, 0),
            new Position(4, 0),
            new Position(4, 3)
        ];

        return new Enemy("gobelin", 10, vitesse, chemin);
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
}
