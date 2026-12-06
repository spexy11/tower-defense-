namespace TowerDefense.Core.Enemies.Movement;

// Suit le chemin, waypoint après waypoint, sans jamais dépasser un virage.
public class PathMovement : IMovementStrategy
{
    private readonly IReadOnlyList<Position> _waypoints;
    private int _nextWaypoint;

    public bool HasArrived => _nextWaypoint >= _waypoints.Count;

    public PathMovement(IReadOnlyList<Position> waypoints)
    {
        _waypoints = waypoints;
        _nextWaypoint = 1; // l'ennemi part du waypoint 0, il vise donc le 1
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
}
