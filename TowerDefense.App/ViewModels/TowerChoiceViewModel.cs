using TowerDefense.Core.Towers;

namespace TowerDefense.App.ViewModels;

public class TowerChoiceViewModel : ViewModelBase
{
    public string Name { get; }
    public int Cost { get; }
    public string Description { get; }

    public string CostText => $"{Cost} or";

    public TowerChoiceViewModel(TowerInfo info)
    {
        Name = info.Name;
        Cost = info.Cost;
        Description = info.Description;
    }
}