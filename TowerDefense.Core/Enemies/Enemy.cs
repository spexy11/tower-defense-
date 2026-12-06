using TowerDefense.Core.Enemies.Movement;

namespace TowerDefense.Core.Enemies;

public class Enemy
{
    public string Name { get; }
    public int MaxHp { get; }
    public double Speed { get; }
    public int Hp { get; private set; }

    public double Resistance { get; }

    public int Reward { get; }

    public int BaseDamage { get; }

    private readonly IMovementStrategy _movement;

    public Position Position { get; private set; }
    public bool HasReachedBase => _movement.HasArrived;
    public bool IsDead => Hp <= 0;

    public Enemy(string name, int maxhp, double speed, double resistance, int reward, int baseDamage,
                 Position spawn, IMovementStrategy movement)
    {
        if (resistance < 0 || resistance >= 1)
            throw new ArgumentOutOfRangeException(nameof(resistance),
                $"La résistance doit être entre 0 et 1 {resistance}).");

        Name = name;
        Hp = maxhp;
        MaxHp = maxhp;
        Speed = speed;
        Resistance = resistance;
        Reward = reward;
        BaseDamage = baseDamage;

        Position = spawn;
        _movement = movement;
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0)
            throw new ArgumentOutOfRangeException(nameof(damage),
                $"Les dégâts ne peuvent pas être négatifs (reçu {damage}).");

        int RealDamage = (int)Math.Ceiling(damage * (1 - Resistance));

        Hp = Math.Max(0, Hp - RealDamage);
    }

    public void Update(double dt)
    {
        Position = _movement.Move(Position, Speed * dt);
    }
}
