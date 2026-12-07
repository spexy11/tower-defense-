namespace TowerDefense.Core.Enemies.Movement;

public interface IMovementStrategy
{
    Position Move(Position current, double distance);
    bool HasArrived { get; }
    double RemainingDistance(Position current);
}
