using TowerDefense.Core.Enemies;
using TowerDefense.Core.Towers.Targeting;

namespace TowerDefense.Core.Towers;

public abstract class Tower
{
    public ITargeting Targeting { get; set; }
    public int Damage { get; private set; }
    public Position Position { get; }
    public double Range { get; private set; }
    public double FireRate { get; private set; }

    public const int MaxLevel = 3;
    public const double UpgradeCostRatio = 0.75;
    public const double SellRatio = 0.7;
    public const double DamageBonusPerLevel = 0.5;
    public const double RangeBonusPerLevel = 0.5;

    public int Cost { get; }
    public int Level { get; private set; } = 1;
    public int TotalSpent { get; private set; }

    public bool CanUpgrade => Level < MaxLevel;
    public int UpgradeCost => (int)(Cost * UpgradeCostRatio);
    public int SellValue => (int)(TotalSpent * SellRatio);

    private readonly int _baseDamage;

    public Tower(ITargeting targeting, int damage, Position position, double range, double fireRate, int cost)
    {
        Targeting = targeting;
        Damage = damage;
        Position = position;
        Range = range;
        FireRate = fireRate;
        Cost = cost;
        TotalSpent = cost;
        _baseDamage = damage;
    }

    public void Upgrade()
    {
        if (!CanUpgrade)
            throw new InvalidOperationException($"La tour est déjà au niveau maximum ({MaxLevel}).");

        TotalSpent += UpgradeCost;
        Level++;
        Damage = (int)Math.Round(_baseDamage * (1 + DamageBonusPerLevel * (Level - 1)));
        Range += RangeBonusPerLevel;
    }

    private double _rechargement;


    protected abstract void Attack(Enemy cible, List<Enemy> enemies);


    public void Update(double dt, List<Enemy> enemies)
    {
        _rechargement = Math.Max(0, _rechargement - dt);

        if (_rechargement > 0)
            return;

        if (Fire(enemies))
            _rechargement = 1 / FireRate;
    }
    private bool Fire(List<Enemy> enemies)
    {

        List<Enemy> aportee = [];
        foreach (Enemy enemy in enemies)
        {
            if (enemy.Position.DistanceTo(Position) <= Range)
            {
                aportee.Add(enemy);
            }

        }
        Enemy? target = Targeting.SelectTarget(aportee, Position);
        if (target != null)
        {
            Attack(target, enemies);
            return true;
        }

        return false;
    }
}
