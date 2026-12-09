using System.Text.Json;
using TowerDefense.Core.Enemies.Movement;
using TowerDefense.Core.Map;

namespace TowerDefense.Core.Enemies;


public class EnemyFactory
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly Dictionary<string, Func<GameMap, IMovementStrategy>> Movements =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["path"] = map => new PathMovement(map.Waypoints),
            ["flying"] = map => new FlyingMovement(map.Base)
        };


    private readonly Dictionary<string, EnemyData> _types = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyCollection<string> TypeNames => _types.Keys;

    public EnemyFactory(IEnumerable<EnemyData> types)
    {
        foreach (EnemyData type in types)
        {
            Verifier(type);

            if (!_types.TryAdd(type.Name, type))
                throw new InvalidDataException($"Le type d'ennemi « {type.Name} » est défini deux fois.");
        }

        if (_types.Count == 0)
            throw new InvalidDataException("Aucun type d'ennemi n'est défini.");
    }

    public static EnemyFactory FromJson(string json)
    {
        List<EnemyData>? types = JsonSerializer.Deserialize<List<EnemyData>>(json, Options);

        if (types == null)
            throw new InvalidDataException("Le fichier des ennemis est vide.");

        return new EnemyFactory(types);
    }

    public static EnemyFactory FromFile(string chemin) => FromJson(File.ReadAllText(chemin));

    public Enemy Create(string typeName, GameMap map)
    {
        if (!_types.TryGetValue(typeName, out EnemyData? type))
            throw new ArgumentException($"Type d'ennemi inconnu : « {typeName} ».", nameof(typeName));

        IMovementStrategy movement = Movements[type.Movement](map);

        return new Enemy(type.Name, type.MaxHp, type.Speed, type.Resistance,
                         type.Reward, type.BaseDamage, map.Spawn, movement);
    }




    private static void Verifier(EnemyData type)
    {
        string nom = string.IsNullOrWhiteSpace(type.Name) ? "(sans nom)" : type.Name;

        if (string.IsNullOrWhiteSpace(type.Name))
            throw new InvalidDataException("Un type d'ennemi n'a pas de nom.");
        if (type.MaxHp <= 0)
            throw new InvalidDataException($"« {nom} » : les PV doivent être positifs (reçu {type.MaxHp}).");
        if (type.Speed <= 0)
            throw new InvalidDataException($"« {nom} » : la vitesse doit être positive (reçu {type.Speed}).");
        if (type.Resistance < 0 || type.Resistance >= 1)
            throw new InvalidDataException($"« {nom} » : la résistance doit être entre 0 et 1 (reçu {type.Resistance}).");
        if (type.Reward < 0 || type.BaseDamage < 0)
            throw new InvalidDataException($"« {nom} » : récompense et dégâts à la base ne peuvent pas être négatifs.");
        if (!Movements.ContainsKey(type.Movement))
            throw new InvalidDataException(
                $"« {nom} » : mouvement inconnu « {type.Movement} » (connus : {string.Join(", ", Movements.Keys)}).");
    }
}
