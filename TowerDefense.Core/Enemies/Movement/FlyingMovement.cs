namespace TowerDefense.Core.Enemies.Movement;

public class FlyingMovement : IMovementStrategy
{
    private readonly Position _base;

    public bool HasArrived { get; private set; }

    public FlyingMovement(Position posBase)
    {
        _base = posBase;
    }

    public Position Move(Position current, double distance)
    {
        if (HasArrived)
            return current;

        double distanceBase = current.DistanceTo(_base);

        if (distanceBase <= distance)
        {
            HasArrived = true;
            return _base;
        }
        double fraction = distance / distanceBase;
        double x = current.X + (_base.X - current.X) * fraction;
        double y = current.Y + (_base.Y - current.Y) * fraction;
        return new Position(x, y);
    }

    public double RemainingDistance(Position current) => HasArrived ? 0 : current.DistanceTo(_base);
}
