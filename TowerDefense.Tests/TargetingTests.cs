using TowerDefense.Core;
using TowerDefense.Core.Enemies;
using TowerDefense.Core.Enemies.Movement;
using TowerDefense.Core.Towers.Targeting;

namespace TowerDefense.Tests;

public class TargetingTests
{

    private static readonly List<Position> Chemin = [new Position(0, 0), new Position(6, 0)];


    private static Enemy MarcheurEn(double x, int pv = 50)
    {
        var enemy = new Enemy("gobelin", pv, 1, 0, 5, 1, Chemin[0], new PathMovement(Chemin));
        enemy.Update(x);
        return enemy;
    }

    private static readonly Position Tour = new Position(1, 1);

    [Fact]
    public void ListeVide_AucuneCible()
    {
        Assert.Null(new NearestTarget().SelectTarget([], Tour));
        Assert.Null(new WeakestTarget().SelectTarget([], Tour));
        Assert.Null(new MostAdvancedTarget().SelectTarget([], Tour));
    }

    [Fact]
    public void PlusProche_ChoisitLeMoinsLoinDeLaTour()
    {
        Enemy loin = MarcheurEn(4);
        Enemy proche = MarcheurEn(1);

        Enemy? cible = new NearestTarget().SelectTarget([loin, proche], Tour);

        Assert.Same(proche, cible);
    }

    [Fact]
    public void PlusFaible_ChoisitLeMoinsDePv()
    {
        Enemy costaud = MarcheurEn(2, pv: 80);
        Enemy blesse = MarcheurEn(3, pv: 10);

        Enemy? cible = new WeakestTarget().SelectTarget([costaud, blesse], Tour);

        Assert.Same(blesse, cible);
    }

    [Fact]
    public void PlusAvance_ChoisitLePlusPresDeLaBase()
    {
        Enemy derriere = MarcheurEn(1);
        Enemy devant = MarcheurEn(4);

        Enemy? cible = new MostAdvancedTarget().SelectTarget([derriere, devant], Tour);

        Assert.Same(devant, cible);
    }

    [Fact]
    public void PlusAvance_UnVolantPeutPasserDevantUnMarcheur()
    {

        List<Position> enL = [new Position(0, 0), new Position(4, 0), new Position(4, 3)];
        var gobelin = new Enemy("gobelin", 50, 1, 0, 5, 1, enL[0], new PathMovement(enL));
        var dragon = new Enemy("dragon", 50, 1, 0, 5, 1, enL[0], new FlyingMovement(enL[^1]));

        gobelin.Update(2);
        dragon.Update(1);

        Enemy? cible = new MostAdvancedTarget().SelectTarget([gobelin, dragon], Tour);

        Assert.Equal(5, gobelin.DistanceToBase, 6);
        Assert.Equal(4, dragon.DistanceToBase, 6);
        Assert.Same(dragon, cible);
    }
}
