using TowerDefense.Core.Enemies;

namespace TowerDefense.Core.Towers.Targeting;


public class MostAdvancedTarget : ITargeting
{
    public Enemy? SelectTarget(List<Enemy> candidats, Position towerPosition)
    {
        Enemy? meilleur = null;

        foreach (Enemy e in candidats)
        {
            if (meilleur == null || e.DistanceToBase < meilleur.DistanceToBase)
                meilleur = e;
        }

        return meilleur;
    }
}
