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
    public Tower(ITargeting targeting, int damage, Position position, double range, double fireRate)
    {
        Targeting = targeting;
        Damage = damage;
        Position = position;
        Range = range;
        FireRate = fireRate;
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
