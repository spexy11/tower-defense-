using TowerDefense.Core.Enemies.Movement;

namespace TowerDefense.Core.Enemies;

public class Enemy
{
    public string Name { get; }
    public int MaxHp { get; }
    public double Speed { get; }
    public int Hp { get; private set; }

    // La façon de bouger est déléguée à une stratégie (chemin, vol...).
    private readonly IMovementStrategy _movement;

    public Position Position { get; private set; }
    public bool HasReachedBase => _movement.HasArrived;
    public bool IsDead => Hp <= 0;

    public Enemy(string name, int maxhp, double speed, Position spawn, IMovementStrategy movement)
    {
        Name = name;
        Hp = maxhp;
        MaxHp = maxhp;
        Speed = speed;

        Position = spawn;
        _movement = movement;
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0)
            throw new ArgumentOutOfRangeException(nameof(damage),
                $"Les dégâts ne peuvent pas être négatifs (reçu {damage}).");

        Hp = Math.Max(0, Hp - damage);
    }

    public void Update(double dt)
    {
        Position = _movement.Move(Position, Speed * dt);
    }
}
