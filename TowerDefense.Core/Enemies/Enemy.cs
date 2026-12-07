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


    public double DistanceToBase => _movement.RemainingDistance(Position);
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

    // Ralentissement en cours (mis par une tour de givre).
    private double _slowFactor = 1;   // 1 = vitesse normale
    private double _slowTimer;        // secondes restantes de ralentissement

    public bool IsSlowed => _slowTimer > 0;

    // Vitesse réelle en ce moment : Speed reste la vitesse "de base" de l'ennemi.
    public double CurrentSpeed => IsSlowed ? Speed * _slowFactor : Speed;

    // factor : 0.5 = moitié de la vitesse. duration : en secondes.
    public void ApplySlow(double factor, double duration)
    {
        if (factor <= 0 || factor > 1)
            throw new ArgumentOutOfRangeException(nameof(factor),
                $"Le facteur de ralentissement doit être entre 0 (exclu) et 1 (reçu {factor}).");
        if (duration < 0)
            throw new ArgumentOutOfRangeException(nameof(duration),
                $"La durée ne peut pas être négative (reçu {duration}).");

        // Si l'ennemi est déjà ralenti, on garde le ralentissement le plus fort.
        _slowFactor = IsSlowed ? Math.Min(_slowFactor, factor) : factor;
        // Un nouveau tir prolonge l'effet, sans jamais le raccourcir.
        _slowTimer = Math.Max(_slowTimer, duration);
    }

    public void Update(double dt)
    {
        Position = _movement.Move(Position, CurrentSpeed * dt);

        _slowTimer = Math.Max(0, _slowTimer - dt);
    }
}
