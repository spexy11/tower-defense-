using TowerDefense.Core.Enemies;

namespace TowerDefense.Core.Towers.Targeting;


public interface ITargeting
{
    Enemy? SelectTarget(List<Enemy> candidats, Position towerPosition);
}
