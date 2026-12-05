namespace TowerDefense.App.ViewModels;

// type de tour dans le panneau construction
// provisoire : viendra des types de tours du Core
public class TowerChoiceViewModel : ViewModelBase
{
    public string Name { get; }
    public int Cost { get; }
    public string Description { get; }

    public string CostText => $"{Cost} or";

    public TowerChoiceViewModel(string name, int cost, string description)
    {
        Name = name;
        Cost = cost;
        Description = description;
    }
}
