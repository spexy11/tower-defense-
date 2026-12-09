using CommunityToolkit.Mvvm.ComponentModel;
using TowerDefense.Core.Towers;

namespace TowerDefense.App.ViewModels;

public partial class TowerViewModel : ViewModelBase
{
    public Tower Model { get; }
    public string Name { get; }

    [ObservableProperty]
    private string _title = "";

    [ObservableProperty]
    private string _stats = "";

    [ObservableProperty]
    private string _upgradeText = "";

    [ObservableProperty]
    private string _sellText = "";

    [ObservableProperty]
    private double _rangeDiameter;

    [ObservableProperty]
    private double _rangeLeft;

    [ObservableProperty]
    private double _rangeTop;

    public TowerViewModel(Tower model, string name, double tileSize)
    {
        Model = model;
        Name = name;
        Refresh(tileSize);
    }

    public void Refresh(double tileSize)
    {
        Title = $"{Name} - niveau {Model.Level} / {Tower.MaxLevel}";
        Stats = $"Dégâts {Model.Damage} · Portée {Model.Range:0.#}";
        UpgradeText = Model.CanUpgrade ? $"Améliorer ({Model.UpgradeCost} or)" : "Niveau maximum";
        SellText = $"Revendre (+{Model.SellValue} or)";

        RangeDiameter = Model.Range * 2 * tileSize;
        RangeLeft = (Model.Position.X + 0.5) * tileSize - RangeDiameter / 2;
        RangeTop = (Model.Position.Y + 0.5) * tileSize - RangeDiameter / 2;
    }
}