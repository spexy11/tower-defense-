namespace TowerDefense.Core.Enemies;


public class EnemyData
{
    public string Name { get; set; } = "";
    public int MaxHp { get; set; }
    public double Speed { get; set; }
    public double Resistance { get; set; }
    public int Reward { get; set; }
    public int BaseDamage { get; set; }

    public string Movement { get; set; } = "";
}
