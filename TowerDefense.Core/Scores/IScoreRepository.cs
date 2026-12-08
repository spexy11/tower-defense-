namespace TowerDefense.Core.Scores;

public interface IScoreRepository
{
    IReadOnlyList<ScoreEntry> LoadAll();
    void SaveAll(IReadOnlyList<ScoreEntry> scores);
}
