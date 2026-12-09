using TowerDefense.Core.Game;

namespace TowerDefense.Core.Scores;

public class HighScores
{
    private readonly IScoreRepository _repository;
    private readonly List<ScoreEntry> _scores;

    public int MaxEntries { get; }
    public IReadOnlyList<ScoreEntry> Top => _scores;

    public HighScores(IScoreRepository repository, int maxEntries = 10)
    {
        ArgumentNullException.ThrowIfNull(repository);
        if (maxEntries <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxEntries), $"Il faut garder au moins un score (reçu {maxEntries}).");

        _repository = repository;
        MaxEntries = maxEntries;
        _scores = Trier(repository.LoadAll()).Take(maxEntries).ToList();
    }

    public bool WouldEnter(int score)
        => _scores.Count < MaxEntries || score > _scores[^1].Score;

    public ScoreEntry Record(string playerName, GameSession session, DateTime date)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (!session.IsGameOver)
            throw new InvalidOperationException("On ne peut enregistrer le score qu'une fois la partie terminée.");

        string nom = string.IsNullOrWhiteSpace(playerName) ? "Joueur" : playerName.Trim();
        var entry = new ScoreEntry(nom, session.Score, session.Map.Nom, session.WavesCompleted, session.IsVictory, date);

        List<ScoreEntry> nouveaux = Trier(_scores.Append(entry)).Take(MaxEntries).ToList();
        _repository.SaveAll(nouveaux);

        _scores.Clear();
        _scores.AddRange(nouveaux);
        return entry;
    }

    private static IEnumerable<ScoreEntry> Trier(IEnumerable<ScoreEntry> scores)
        => scores.OrderByDescending(s => s.Score).ThenBy(s => s.Date);
}
