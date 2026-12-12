namespace TowerDefense.Core.Waves;

public interface IWaveProvider
{
    int? TotalWaves { get; }
    bool HasWave(int number);
    WaveData GetWave(int number);
}

public class FixedWaves(IReadOnlyList<WaveData> waves) : IWaveProvider
{
    public int? TotalWaves => waves.Count;
    public bool HasWave(int number) => number >= 1 && number <= waves.Count;
    public WaveData GetWave(int number) => waves[number - 1];
}

public class EndlessWaves(IReadOnlyList<WaveData> waves) : IWaveProvider
{
    public int? TotalWaves => null;
    public bool HasWave(int number) => number >= 1 && waves.Count > 0;

    public WaveData GetWave(int number)
    {
        int tour = (number - 1) / waves.Count + 1;
        return new WaveData
        {
            Groups = waves[(number - 1) % waves.Count].Groups
                .Select(g => new GroupData { Enemy = g.Enemy, Count = g.Count * tour, Interval = g.Interval })
                .ToList()
        };
    }
}
