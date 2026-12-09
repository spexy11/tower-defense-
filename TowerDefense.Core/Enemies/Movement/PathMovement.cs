namespace TowerDefense.Core.Enemies.Movement;


public class PathMovement : IMovementStrategy
{
    private readonly IReadOnlyList<Position> _waypoints;
    private int _nextWaypoint;

    public bool HasArrived => _nextWaypoint >= _waypoints.Count;

    public PathMovement(IReadOnlyList<Position> waypoints)
    {
        _waypoints = waypoints;
        _nextWaypoint = 1;
    }

    public Position Move(Position current, double distance)
    {
        double pasRestant = distance;

        while (pasRestant > 0 && !HasArrived)
        {
            Position cible = _waypoints[_nextWaypoint];
            double distanceCible = current.DistanceTo(cible);

            if (distanceCible <= pasRestant)
            {
                current = cible;
                pasRestant -= distanceCible;
                _nextWaypoint++;
            }
            else
            {
                double fraction = pasRestant / distanceCible;
                double x = current.X + (cible.X - current.X) * fraction;
                double y = current.Y + (cible.Y - current.Y) * fraction;
                current = new Position(x, y);
                pasRestant = 0;
            }
        }

        return current;
    }

    public double RemainingDistance(Position current)
    {
        if (HasArrived)
            return 0;

        double total = current.DistanceTo(_waypoints[_nextWaypoint]);

        for (int i = _nextWaypoint; i < _waypoints.Count - 1; i++)
            total += _waypoints[i].DistanceTo(_waypoints[i + 1]);

        return total;
    }
}
