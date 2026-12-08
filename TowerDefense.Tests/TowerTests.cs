using TowerDefense.Core;
using TowerDefense.Core.Enemies;
using TowerDefense.Core.Enemies.Movement;
using TowerDefense.Core.Towers;
using TowerDefense.Core.Towers.Targeting;

namespace TowerDefense.Tests;

public class TowerTests
{

    private class PremierAPortee : ITargeting
    {
        public Enemy? SelectTarget(List<Enemy> candidats, Position towerPosition)
            => candidats.Count > 0 ? candidats[0] : null;
    }
    private static Enemy EnnemiEn(double x, double y, int pv = 100)
    {
        var debut = new Position(x, y);
        var fin = new Position(x + 10, y);
        return new Enemy("cible", pv, 1, 0, 5, 1, debut, new PathMovement([debut, fin]));
    }

    [Fact]
    public void Archer_ToucheUneCibleAPortee()
    {
        var archer = new ArcherTower(new PremierAPortee(), new Position(0, 0));
        Enemy cible = EnnemiEn(2, 0); // à 2 cases, portée 3

        archer.Update(0.016, [cible]);

        Assert.Equal(100 - ArcherTower.BaseDamage, cible.Hp);
    }

    [Fact]
    public void Archer_NeTirePasHorsDePortee()
    {
        var archer = new ArcherTower(new PremierAPortee(), new Position(0, 0));
        Enemy loin = EnnemiEn(5, 0);

        archer.Update(0.016, [loin]);

        Assert.Equal(100, loin.Hp);
    }

    [Fact]
    public void Archer_TouchePileALaLimiteDePortee()
    {
        var archer = new ArcherTower(new PremierAPortee(), new Position(0, 0));
        Enemy auBord = EnnemiEn(3, 0); // exactement 3 cases : <= Range

        archer.Update(0.016, [auBord]);

        Assert.Equal(100 - ArcherTower.BaseDamage, auBord.Hp);
    }

    [Fact]
    public void Archer_RespecteSaCadence()
    {
        var archer = new ArcherTower(new PremierAPortee(), new Position(0, 0)); // 2 tirs/s
        Enemy cible = EnnemiEn(1, 0);

        archer.Update(0.25, [cible]); // tir (prête au départ)
        archer.Update(0.25, [cible]); // rechargement : 0,25 s restant -> attend
        archer.Update(0.25, [cible]); // rechargée -> tir
        archer.Update(0.25, [cible]); // attend

        Assert.Equal(100 - 2 * ArcherTower.BaseDamage, cible.Hp); // 2 tirs en 1 seconde
    }

    [Fact]
    public void Canon_ToucheLaCibleEtSesVoisins()
    {
        var canon = new CanonTower(new PremierAPortee(), new Position(0, 0));
        Enemy cible = EnnemiEn(2, 0);
        Enemy voisin = EnnemiEn(2.5, 0);   // à 0,5 case de la cible : dans l'explosion
        Enemy eloigne = EnnemiEn(2, 2);    // à 2 cases de la cible : hors de l'explosion

        canon.Update(0.016, [cible, voisin, eloigne]);

        Assert.Equal(100 - CanonTower.BaseDamage, cible.Hp);
        Assert.Equal(100 - CanonTower.BaseDamage, voisin.Hp);
        Assert.Equal(100, eloigne.Hp);
    }

    [Fact]
    public void Givre_RalentitLaCible()
    {
        var givre = new FrostTower(new PremierAPortee(), new Position(0, 0));
        Enemy cible = EnnemiEn(1, 0); // vitesse 1

        givre.Update(0.016, [cible]);

        Assert.Equal(100 - FrostTower.BaseDamage, cible.Hp);
        Assert.True(cible.IsSlowed);
        Assert.Equal(0.5, cible.CurrentSpeed);
    }

    [Fact]
    public void Ralentissement_FaitAvancerMoinsVite_PuisSArrete()
    {
        Enemy enemy = EnnemiEn(0, 0); // vitesse 1, va vers la droite
        enemy.ApplySlow(0.5, 2);

        enemy.Update(2); // 2 s à vitesse 0,5 -> 1 case
        Assert.Equal(new Position(1, 0), enemy.Position);
        Assert.False(enemy.IsSlowed);  // l'effet est terminé

        enemy.Update(1); // 1 s à vitesse normale -> 1 case de plus
        Assert.Equal(new Position(2, 0), enemy.Position);
    }

    [Fact]
    public void Ralentissement_FacteurInvalide_Refuse()
    {
        Enemy enemy = EnnemiEn(0, 0);

        Assert.Throws<ArgumentOutOfRangeException>(() => enemy.ApplySlow(0, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => enemy.ApplySlow(1.5, 2));
    }

    [Fact]
    public void NouvelleTour_Niveau1_EtValeursDArgent()
    {
        var archer = new ArcherTower(new PremierAPortee(), new Position(0, 0));

        Assert.Equal(1, archer.Level);
        Assert.Equal(50, archer.Cost);
        Assert.Equal(50, archer.TotalSpent);
        Assert.Equal(37, archer.UpgradeCost);
        Assert.Equal(35, archer.SellValue);
        Assert.True(archer.CanUpgrade);
    }

    [Fact]
    public void Upgrade_AmelioreLaTourEtCompteLArgentDepense()
    {
        var archer = new ArcherTower(new PremierAPortee(), new Position(0, 0));

        archer.Upgrade();

        Assert.Equal(2, archer.Level);
        Assert.Equal(15, archer.Damage);
        Assert.Equal(3.5, archer.Range);
        Assert.Equal(87, archer.TotalSpent);
        Assert.Equal(60, archer.SellValue);
    }

    [Fact]
    public void Upgrade_AuNiveauMax_Refuse()
    {
        var archer = new ArcherTower(new PremierAPortee(), new Position(0, 0));
        archer.Upgrade();
        archer.Upgrade();

        Assert.Equal(3, archer.Level);
        Assert.Equal(20, archer.Damage);
        Assert.False(archer.CanUpgrade);
        Assert.Throws<InvalidOperationException>(() => archer.Upgrade());
    }
}
