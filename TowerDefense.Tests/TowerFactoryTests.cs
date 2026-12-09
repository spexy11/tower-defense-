using TowerDefense.Core;
using TowerDefense.Core.Enemies;
using TowerDefense.Core.Towers;
using TowerDefense.Core.Towers.Targeting;

namespace TowerDefense.Tests;

public class TowerFactoryTests
{
    private class TourDeTest : Tower
    {
        public TourDeTest(ITargeting targeting, Position position)
            : base(targeting, 1, position, 1, 1, 10)
        {
        }

        protected override void Attack(Enemy cible, List<Enemy> enemies)
        {
        }
    }

    [Fact]
    public void ParDefaut_LesTroisTours_DansLOrdre()
    {
        TowerFactory factory = TowerFactory.CreateDefault();

        Assert.Equal(["Archer", "Canon", "Givre"], factory.Types.Select(t => t.Name));
        Assert.Equal(80, factory.GetInfo("Canon").Cost);
    }

    [Fact]
    public void Create_FabriqueLaBonneTourAuBonEndroit()
    {
        TowerFactory factory = TowerFactory.CreateDefault();
        var targeting = new NearestTarget();

        Tower tour = factory.Create("givre", new Position(3, 2), targeting);

        Assert.IsType<FrostTower>(tour);
        Assert.Equal(new Position(3, 2), tour.Position);
        Assert.Same(targeting, tour.Targeting);
    }

    [Fact]
    public void Create_TypeInconnu_Refuse()
    {
        TowerFactory factory = TowerFactory.CreateDefault();

        Assert.Throws<ArgumentException>(() => factory.Create("Laser", new Position(0, 0), new NearestTarget()));
    }

    [Fact]
    public void Register_AjouteUneNouvelleTourSansModifierLaFactory()
    {
        TowerFactory factory = TowerFactory.CreateDefault();

        factory.Register(new TowerInfo("Test", 10, "Tour ajoutée de l'extérieur"),
                         (targeting, position) => new TourDeTest(targeting, position));

        Assert.Equal(4, factory.Types.Count);
        Assert.IsType<TourDeTest>(factory.Create("Test", new Position(0, 0), new NearestTarget()));
    }

    [Fact]
    public void Register_NomEnDouble_Refuse()
    {
        TowerFactory factory = TowerFactory.CreateDefault();

        Assert.Throws<ArgumentException>(() =>
            factory.Register(new TowerInfo("archer", 10, "doublon"),
                             (targeting, position) => new TourDeTest(targeting, position)));
    }
}
