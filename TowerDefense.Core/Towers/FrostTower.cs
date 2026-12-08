using TowerDefense.Core.Enemies;
using TowerDefense.Core.Towers.Targeting;

namespace TowerDefense.Core.Towers;

public class FrostTower : Tower
{
    public const int BaseDamage = 3;
    public const double BaseRange = 2.5;
    public const double BaseFireRate = 1;
    public const int Price = 60;

    public double SlowFactor { get; } = 0.5;
    public double SlowDuration { get; } = 2;

    public FrostTower(ITargeting targeting, Position position)
        : base(targeting, BaseDamage, position, BaseRange, BaseFireRate, Price)
    {
    }

    protected override void Attack(Enemy cible, List<Enemy> enemies)
    {
        cible.TakeDamage(Damage);
        cible.ApplySlow(SlowFactor, SlowDuration);
    }
}
