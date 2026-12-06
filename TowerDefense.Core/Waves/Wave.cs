namespace TowerDefense.Core.Waves;


public class Wave
{

    private readonly Queue<(string Enemy, double Delay)> _aVenir = new();


    private double _chrono;

    public int TotalEnemies { get; }
    public bool IsFinishedSpawning => _aVenir.Count == 0;

    public Wave(WaveData data)
    {
        bool premier = true;

        foreach (GroupData groupe in data.Groups)
        {
            for (int i = 0; i < groupe.Count; i++)
            {

                _aVenir.Enqueue((groupe.Enemy, premier ? 0 : groupe.Interval));
                premier = false;
            }
        }

        TotalEnemies = _aVenir.Count;
    }


    public IReadOnlyList<string> Update(double dt)
    {
        var aFaireApparaitre = new List<string>();
        _chrono += dt;


        while (_aVenir.Count > 0 && _chrono >= _aVenir.Peek().Delay)
        {
            var (enemy, delay) = _aVenir.Dequeue();
            _chrono -= delay;
            aFaireApparaitre.Add(enemy);
        }

        return aFaireApparaitre;
    }
}
