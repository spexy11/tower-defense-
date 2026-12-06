using System.Text.Json;

namespace TowerDefense.Core.Waves;

// Lit les vagues dans waves.json et vérifie tout dès le chargement.
public static class WaveLoader
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static List<WaveData> LoadAllFromFile(string chemin, IEnumerable<string> ennemisConnus)
        => LoadAll(File.ReadAllText(chemin), ennemisConnus);

    // ennemisConnus : les noms que la factory sait fabriquer (factory.TypeNames).
    public static List<WaveData> LoadAll(string json, IEnumerable<string> ennemisConnus)
    {
        List<WaveData>? vagues = JsonSerializer.Deserialize<List<WaveData>>(json, Options);

        if (vagues == null || vagues.Count == 0)
            throw new InvalidDataException("Le fichier des vagues ne contient aucune vague.");

        var connus = new HashSet<string>(ennemisConnus, StringComparer.OrdinalIgnoreCase);

        for (int v = 0; v < vagues.Count; v++)
        {
            if (vagues[v].Groups.Count == 0)
                throw new InvalidDataException($"Vague {v + 1} : aucun groupe d'ennemis.");

            foreach (GroupData groupe in vagues[v].Groups)
            {
                if (!connus.Contains(groupe.Enemy))
                    throw new InvalidDataException(
                        $"Vague {v + 1} : ennemi inconnu « {groupe.Enemy} » (connus : {string.Join(", ", connus)}).");
                if (groupe.Count <= 0)
                    throw new InvalidDataException(
                        $"Vague {v + 1}, « {groupe.Enemy} » : le nombre doit être positif (reçu {groupe.Count}).");
                if (groupe.Interval <= 0)
                    throw new InvalidDataException(
                        $"Vague {v + 1}, « {groupe.Enemy} » : l'intervalle doit être positif (reçu {groupe.Interval}).");
            }
        }

        return vagues;
    }
}
