using TowerDefense.Core;
namespace TowerDefense.Tests;

public class PositionTests
{
    [Fact]
    public void PositionTests1()
    {
        Position depart = new Position(0, 0);
        Position arriver = new Position(2, 2);
        double distance = arriver.DistanceTo(depart);
        Assert.Equal(Math.Sqrt(8), distance, 6);




    }
}
