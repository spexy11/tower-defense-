namespace TowerDefense.Core.Waves;

// Un groupe d'ennemis identiques dans une vague, tel qu'écrit dans waves.json.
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
