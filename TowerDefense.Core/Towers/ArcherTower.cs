using TowerDefense.Core.Enemies;
using TowerDefense.Core.Towers.Targeting;

namespace TowerDefense.Core.Towers;


public class ArcherTower : Tower
{
    public const int BaseDamage = 10;
    public const double BaseRange = 3;
    public const double BaseFireRate = 2;
    public const int Price = 50;

    public ArcherTower(ITargeting targeting, Position position)
        : base(targeting, BaseDamage, position, BaseRange, BaseFireRate, Price)
    {
    }

    protected override void Attack(Enemy cible, List<Enemy> enemies)
    {
        cible.TakeDamage(Damage);
    }
}
