using TowerDefense.Core.Players;

namespace TowerDefense.Tests;

public class PlayerTests
{
    [Fact]
    public void NouveauJoueur_AValeursDeDepart()
    {
        Player player = new Player(100, 20);

        Assert.Equal(100, player.Gold);
        Assert.Equal(20, player.BaseHealth);
        Assert.False(player.IsDefeated);
    }

    [Fact]
    public void CanAfford_SelonLOr()
    {
        Player player = new Player(100, 20);

        Assert.True(player.CanAfford(100));
        Assert.False(player.CanAfford(120));
    }

    [Fact]
    public void Spend_RetireLOr()
    {
        Player player = new Player(100, 20);

        player.Spend(30);

        Assert.Equal(70, player.Gold);
    }

    [Fact]
    public void Spend_PasAssezDOr_RefuseEtNeRetireRien()
    {
        Player player = new Player(100, 20);

        Assert.Throws<InvalidOperationException>(() => player.Spend(120));
        Assert.Equal(100, player.Gold);
    }

    [Fact]
    public void Earn_AjouteDeLOr()
    {
        Player player = new Player(100, 20);

        player.Earn(15);

        Assert.Equal(115, player.Gold);
    }

    [Fact]
    public void Earn_Negatif_LanceUneException()
    {
        Player player = new Player(100, 20);

        Assert.Throws<ArgumentOutOfRangeException>(() => player.Earn(-10));
    }

    [Fact]
    public void TakeBaseDamage_TropDeDegats_VieAZeroEtDefaite()
    {
        Player player = new Player(100, 20);

        player.TakeBaseDamage(50);

        Assert.Equal(0, player.BaseHealth);
        Assert.True(player.IsDefeated);
    }
}
