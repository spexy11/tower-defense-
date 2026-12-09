using TowerDefense.Core.Enemies;

namespace TowerDefense.Core.Towers.Targeting;


public class NearestTarget : ITargeting
{
    public Enemy? SelectTarget(List<Enemy> candidats, Position towerPosition)
    {
        Enemy? meilleur = null;

        foreach (Enemy e in candidats)
        {
            if (meilleur == null || e.Position.DistanceTo(towerPosition) < meilleur.Position.DistanceTo(towerPosition))
                meilleur = e;
        }

        return meilleur;
    }
}
