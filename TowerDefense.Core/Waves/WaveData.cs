namespace TowerDefense.Core.Waves;


public class GroupData
{
    public string Enemy { get; set; } = "";
    public int Count { get; set; }
    public double Interval { get; set; }
}


public class WaveData
{
    public List<GroupData> Groups { get; set; } = new();
}
