using TowerDefense.Core.Towers.Targeting;

namespace TowerDefense.Core.Towers;

public record TowerInfo(string Name, int Cost, string Description);

public class TowerFactory
{
    private readonly Dictionary<string, (TowerInfo Info, Func<ITargeting, Position, Tower> Create)> _types =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly List<TowerInfo> _ordre = new();

    public IReadOnlyList<TowerInfo> Types => _ordre;

    public static TowerFactory CreateDefault()
    {
        var factory = new TowerFactory();
        factory.Register(new TowerInfo("Archer", ArcherTower.Price, "Tir simple sur une cible"),
                         (targeting, position) => new ArcherTower(targeting, position));
        factory.Register(new TowerInfo("Canon", CanonTower.Price, "Dégâts de zone"),
                         (targeting, position) => new CanonTower(targeting, position));
        factory.Register(new TowerInfo("Givre", FrostTower.Price, "Ralentit les ennemis"),
                         (targeting, position) => new FrostTower(targeting, position));
        return factory;
    }

    public void Register(TowerInfo info, Func<ITargeting, Position, Tower> create)
    {
        ArgumentNullException.ThrowIfNull(info);
        ArgumentNullException.ThrowIfNull(create);

        if (!_types.TryAdd(info.Name, (info, create)))
            throw new ArgumentException($"Le type de tour « {info.Name} » existe déjà.", nameof(info));

        _ordre.Add(info);
    }

    public TowerInfo GetInfo(string name) => Trouver(name).Info;

    public Tower Create(string name, Position position, ITargeting targeting)
        => Trouver(name).Create(targeting, position);

    private (TowerInfo Info, Func<ITargeting, Position, Tower> Create) Trouver(string name)
    {
        if (!_types.TryGetValue(name, out var type))
            throw new ArgumentException($"Type de tour inconnu : « {name} ».", nameof(name));

        return type;
    }
}
