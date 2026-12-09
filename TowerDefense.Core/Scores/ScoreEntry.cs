namespace TowerDefense.Core.Scores;

public record ScoreEntry(string PlayerName, int Score, string MapName, int WavesCompleted, bool Victory, DateTime Date);
