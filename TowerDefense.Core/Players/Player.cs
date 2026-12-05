namespace TowerDefense.Core.Players;

public class Player
{
    public int Gold { get; private set; }
    public int BaseHealth { get; private set; }

    public bool IsDefeated => BaseHealth <= 0;

    public Player(int startingGold, int startingBaseHealth)
    {
        if (startingGold < 0)
            throw new ArgumentOutOfRangeException(nameof(startingGold),
                $"L'or de départ ne peut pas être négatif (reçu {startingGold}).");

        if (startingBaseHealth <= 0)
            throw new ArgumentOutOfRangeException(nameof(startingBaseHealth),
                $"La base doit commencer avec de la vie (reçu {startingBaseHealth}).");

        Gold = startingGold;
        BaseHealth = startingBaseHealth;
    }

    public bool CanAfford(int cost) => cost <= Gold;

    public void Spend(int cost)
    {
        if (cost < 0)
            throw new ArgumentOutOfRangeException(nameof(cost),
                $"Un coût ne peut pas être négatif (reçu {cost}).");

        if (!CanAfford(cost))
            throw new InvalidOperationException(
                $"Pas assez d'or : {Gold} disponible, {cost} demandé.");

        Gold -= cost;
    }

    public void Earn(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount),
                $"Un gain ne peut pas être négatif (reçu {amount}).");

        Gold += amount;
    }

    public void TakeBaseDamage(int damage)
    {
        if (damage < 0)
            throw new ArgumentOutOfRangeException(nameof(damage),
                $"Les dégâts ne peuvent pas être négatifs (reçu {damage}).");

        BaseHealth = Math.Max(0, BaseHealth - damage);
    }
}
