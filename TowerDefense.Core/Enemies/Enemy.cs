namespace TowerDefense.Core.Enemies;

public class Enemy
{
    public string Name { get; }
    public int MaxHp { get; }
    public double Speed { get; }
    public int Hp { get; private set; }
    private readonly IReadOnlyList<Position> _waypoints;
    private int _nextWaypoint;
    public Position Position { get; private set; }
    public bool HasReachedBase => _nextWaypoint >= _waypoints.Count;
    public bool IsDead => Hp <= 0;

    public Enemy(string name, int maxhp, double speed, IReadOnlyList<Position> waypoints)
    {
        Name = name;
        Hp = maxhp;
        MaxHp = maxhp;
        Speed = speed;

        _waypoints = waypoints;
        Position = waypoints[0];
        _nextWaypoint = 1;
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
        double pasRestant = Speed * dt;

        while (pasRestant > 0 && !HasReachedBase)
        {
            Position cible = _waypoints[_nextWaypoint];
            double distance = Position.DistanceTo(cible);

            if (distance <= pasRestant)
            {
                Position = cible;
                pasRestant -= distance;
                _nextWaypoint++;
            }
            else
            {

                double fraction = pasRestant / distance;
                double x = Position.X + (cible.X - Position.X) * fraction;
                double y = Position.Y + (cible.Y - Position.Y) * fraction;
                Position = new Position(x, y);
                pasRestant = 0;
            }
        }
    }
}
