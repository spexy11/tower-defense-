using TowerDefense.Core.Enemies;
using TowerDefense.Core.Towers.Targeting;

namespace TowerDefense.Core.Towers;

public class CanonTower : Tower
{
    public const int BaseDamage = 15;
    public const double BaseRange = 2.5;
    public const double BaseFireRate = 0.8;


    public double SplashRadius { get; } = 1;

    public CanonTower(ITargeting targeting, Position position)
        : base(targeting, BaseDamage, position, BaseRange, BaseFireRate)
    {
    }

    protected override void Attack(Enemy cible, List<Enemy> enemies)
    {

        foreach (Enemy enemy in enemies)
        {
            if (enemy.Position.DistanceTo(cible.Position) <= SplashRadius)
                enemy.TakeDamage(Damage);
        }
    }
}
