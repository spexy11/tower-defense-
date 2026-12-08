namespace TowerDefense.Core.Towers.Targeting;

public record TargetingOption(string Name, Func<ITargeting> Create);

public static class TargetingOptions
{
    public static IReadOnlyList<TargetingOption> All { get; } =
    [
        new TargetingOption("Plus proche", () => new NearestTarget()),
        new TargetingOption("Plus faible", () => new WeakestTarget()),
        new TargetingOption("Plus avancé", () => new MostAdvancedTarget())
    ];

    public static TargetingOption Default => All[0];
}
