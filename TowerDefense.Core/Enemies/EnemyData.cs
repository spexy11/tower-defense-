namespace TowerDefense.Core.Enemies;

// Un type d'ennemi tel qu'il est écrit dans enemies.json (simple boîte de données).
// EnemyFactory s'en sert pour fabriquer de vrais objets Enemy.
public class EnemyData
{
    public string Name { get; set; } = "";
    public int MaxHp { get; set; }
    public double Speed { get; set; }
    public double Resistance { get; set; }
    public int Reward { get; set; }
    public int BaseDamage { get; set; }

    // "path" (suit le chemin) ou "flying" (vole tout droit vers la base).
    public string Movement { get; set; } = "";
}
