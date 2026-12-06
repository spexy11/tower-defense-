using TowerDefense.Core.Enemies;
using TowerDefense.Core.Map;
using TowerDefense.Core.Players;
using TowerDefense.Core.Waves;

namespace TowerDefense.Core.Game;


public class GameSession
{
    private readonly EnemyFactory _factory;
    private readonly IReadOnlyList<WaveData> _waves;
    private readonly List<Enemy> _enemies = new();
    private Wave? _currentWave;

    public GameMap Map { get; }
    public Player Player { get; }


    public IReadOnlyList<Enemy> Enemies => _enemies;


    public event Action<Enemy>? EnemySpawned;
    public event Action<Enemy>? EnemyRemoved;


    public int WaveNumber { get; private set; }
    public int TotalWaves => _waves.Count;


    public bool IsWaveInProgress =>
        _currentWave != null && (!_currentWave.IsFinishedSpawning || _enemies.Count > 0);

    public bool IsDefeat => Player.IsDefeated;
    public bool IsVictory => !IsDefeat && WaveNumber == TotalWaves && !IsWaveInProgress;
    public bool IsGameOver => IsDefeat || IsVictory;


    public bool CanStartWave => !IsGameOver && !IsWaveInProgress && WaveNumber < TotalWaves;

    public GameSession(GameMap map, EnemyFactory factory, IReadOnlyList<WaveData> waves,
                       int startingGold, int startingBaseHealth)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(waves);

        if (waves.Count == 0)
            throw new ArgumentException("Il faut au moins une vague.", nameof(waves));

        Map = map;
        _factory = factory;
        _waves = waves;
        Player = new Player(startingGold, startingBaseHealth);
    }

    public void StartWave()
    {
        if (!CanStartWave)
            throw new InvalidOperationException("Impossible de lancer une vague maintenant.");

        WaveNumber++;
        _currentWave = new Wave(_waves[WaveNumber - 1]);
    }


    public void Update(double dt)
    {
        if (dt < 0)
            throw new ArgumentOutOfRangeException(nameof(dt), $"dt ne peut pas être négatif (reçu {dt}).");

        if (IsGameOver)
            return;


        if (_currentWave != null)
        {
            foreach (string nom in _currentWave.Update(dt))
            {
                Enemy enemy = _factory.Create(nom, Map);
                _enemies.Add(enemy);
                EnemySpawned?.Invoke(enemy);
            }
        }


        foreach (Enemy enemy in _enemies)
            enemy.Update(dt);


        RetirerSi(e => e.IsDead, e => Player.Earn(e.Reward));


        RetirerSi(e => e.HasReachedBase, e => Player.TakeBaseDamage(e.BaseDamage));
    }

    private void RetirerSi(Predicate<Enemy> condition, Action<Enemy> effet)
    {
        List<Enemy> aRetirer = _enemies.FindAll(condition);

        foreach (Enemy enemy in aRetirer)
        {
            effet(enemy);
            _enemies.Remove(enemy);
            EnemyRemoved?.Invoke(enemy);
        }
    }
}
