namespace TowerDefense.Core.Map;

public class PointData
{
    public int X { get; set; }
    public int Y { get; set; }
}

public class MapData
{
    public string Nom { get; set; } = "";
    public int Largeur { get; set; }
    public int Hauteur { get; set; }
    public List<PointData> Waypoints { get; set; } = new();
}