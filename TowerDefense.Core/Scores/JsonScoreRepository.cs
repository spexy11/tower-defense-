using System.Text.Json;

namespace TowerDefense.Core.Scores;

public class JsonScoreRepository : IScoreRepository
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    private readonly string _chemin;

    public JsonScoreRepository(string chemin)
    {
        if (string.IsNullOrWhiteSpace(chemin))
            throw new ArgumentException("Le chemin du fichier des scores est vide.", nameof(chemin));

        _chemin = chemin;
    }

    public IReadOnlyList<ScoreEntry> LoadAll()
    {
        if (!File.Exists(_chemin))
            return [];

        try
        {
            return JsonSerializer.Deserialize<List<ScoreEntry>>(File.ReadAllText(_chemin), Options) ?? [];
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException($"Le fichier des scores est illisible : {ex.Message}", ex);
        }
    }

    public void SaveAll(IReadOnlyList<ScoreEntry> scores)
    {
        string? dossier = Path.GetDirectoryName(_chemin);
        if (!string.IsNullOrEmpty(dossier))
            Directory.CreateDirectory(dossier);

        File.WriteAllText(_chemin, JsonSerializer.Serialize(scores, Options));
    }
}
