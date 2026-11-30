using System;

namespace TowerDefense.Core;

public record struct Position
{
    public double X { get; private set; }
    public double Y { get; private set; }
    public Position(double x, double y)
    {
        X = x;
        Y = y;
    }
    public readonly double DistanceTo(Position other)
    {
        var dx = X - other.X;
        var dy = Y - other.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}
