using TowerDefense.Core.Enemies;

namespace TowerDefense.Core.Towers.Targeting;

public class WeakestTarget : ITargeting
{
    public Enemy? SelectTarget(List<Enemy> candidats, Position towerPosition)
    {
        Enemy? meilleur = null;

        foreach (Enemy e in candidats)
        {
            if (meilleur == null || e.Hp < meilleur.Hp)
                meilleur = e;
        }

        return meilleur;
    }
}
