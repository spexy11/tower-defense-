using TowerDefense.Core.Scores;

namespace TowerDefense.App.ViewModels;

public class ScoreLineViewModel : ViewModelBase
{
    public int Rank { get; }
    public string PlayerName { get; }
    public int Score { get; }
    public string MapName { get; }
    public string Result { get; }
    public string Date { get; }

    public ScoreLineViewModel(int rank, ScoreEntry entry)
    {
        Rank = rank;
        PlayerName = entry.PlayerName;
        Score = entry.Score;
        MapName = entry.MapName;
        Result = entry.Victory ? "Victoire" : $"{entry.WavesCompleted} vague(s)";
        Date = entry.Date.ToString("dd/MM/yyyy");
    }
}