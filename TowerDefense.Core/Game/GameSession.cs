using TowerDefense.Core.Enemies;
using TowerDefense.Core.Map;
using TowerDefense.Core.Players;
using TowerDefense.Core.Towers;
using TowerDefense.Core.Towers.Targeting;
using TowerDefense.Core.Waves;

namespace TowerDefense.Core.Game;


public class GameSession
{
    private readonly EnemyFactory _factory;
    private readonly IWaveProvider _waves;
    private readonly List<Enemy> _enemies = new();
    private readonly List<Tower> _towers = new();
    private Wave? _currentWave;

    public GameMap Map { get; }
    public Player Player { get; }
    public TowerFactory Towers { get; }

    public IReadOnlyList<Enemy> Enemies => _enemies;
    public IReadOnlyList<Tower> BuiltTowers => _towers;

    public event Action<Enemy>? EnemySpawned;
    public event Action<Enemy>? EnemyRemoved;
    public event Action<Tower>? TowerBuilt;
    public event Action<Tower>? TowerRemoved;


    public int WaveNumber { get; private set; }
    public int? TotalWaves => _waves.TotalWaves;
    public bool IsEndless => TotalWaves == null;

    public const int PointsPerKill = 10;
    public const int PointsPerWave = 100;
    public const int VictoryBonus = 500;
    public const int PointsPerBaseHealth = 20;

    public int EnemiesKilled { get; private set; }
    public int WavesCompleted { get; private set; }
    private bool _currentWaveCounted;

    public int Score =>
        EnemiesKilled * PointsPerKill
        + WavesCompleted * PointsPerWave
        + (IsVictory ? VictoryBonus + Player.BaseHealth * PointsPerBaseHealth : 0);


    public bool IsWaveInProgress =>
        _currentWave != null && (!_currentWave.IsFinishedSpawning || _enemies.Count > 0);

    public bool IsDefeat => Player.IsDefeated;
    public bool IsVictory => !IsDefeat && !IsEndless && WaveNumber == TotalWaves && !IsWaveInProgress;
    public bool IsGameOver => IsDefeat || IsVictory;


    public bool CanStartWave => !IsGameOver && !IsWaveInProgress && _waves.HasWave(WaveNumber + 1);

    public GameSession(GameMap map, EnemyFactory factory, IReadOnlyList<WaveData> waves,
                       int startingGold, int startingBaseHealth, TowerFactory? towerFactory = null)
        : this(map, factory, new FixedWaves(waves ?? throw new ArgumentNullException(nameof(waves))),
               startingGold, startingBaseHealth, towerFactory)
    {
    }

    public GameSession(GameMap map, EnemyFactory factory, IWaveProvider waves,
                       int startingGold, int startingBaseHealth, TowerFactory? towerFactory = null)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(waves);

        if (!waves.HasWave(1))
            throw new ArgumentException("Il faut au moins une vague.", nameof(waves));

        Map = map;
        _factory = factory;
        _waves = waves;
        Player = new Player(startingGold, startingBaseHealth);
        Towers = towerFactory ?? TowerFactory.CreateDefault();
    }

    public Tower? GetTowerAt(int x, int y)
        => _towers.Find(t => t.Position == new Position(x, y));

    public bool CanBuildTower(int x, int y, string towerName)
        => !IsGameOver
           && Map.CanBuild(x, y)
           && GetTowerAt(x, y) == null
           && Player.CanAfford(Towers.GetInfo(towerName).Cost);

    public Tower BuildTower(int x, int y, string towerName, ITargeting? targeting = null)
    {
        if (IsGameOver)
            throw new InvalidOperationException("La partie est terminée.");
        if (!Map.CanBuild(x, y))
            throw new InvalidOperationException($"La case ({x}, {y}) n'est pas constructible.");
        if (GetTowerAt(x, y) != null)
            throw new InvalidOperationException($"Il y a déjà une tour en ({x}, {y}).");

        TowerInfo info = Towers.GetInfo(towerName);
        Player.Spend(info.Cost);

        Tower tower = Towers.Create(towerName, new Position(x, y), targeting ?? TargetingOptions.Default.Create());
        _towers.Add(tower);
        TowerBuilt?.Invoke(tower);
        return tower;
    }

    public bool CanUpgradeTower(Tower tower)
        => !IsGameOver && _towers.Contains(tower) && tower.CanUpgrade && Player.CanAfford(tower.UpgradeCost);

    public void UpgradeTower(Tower tower)
    {
        VerifierTour(tower);
        if (!tower.CanUpgrade)
            throw new InvalidOperationException("La tour est déjà au niveau maximum.");

        Player.Spend(tower.UpgradeCost);
        tower.Upgrade();
    }

    public void SellTower(Tower tower)
    {
        VerifierTour(tower);

        Player.Earn(tower.SellValue);
        _towers.Remove(tower);
        TowerRemoved?.Invoke(tower);
    }

    public void SetTargeting(Tower tower, ITargeting targeting)
    {
        VerifierTour(tower);
        ArgumentNullException.ThrowIfNull(targeting);

        tower.Targeting = targeting;
    }

    private void VerifierTour(Tower tower)
    {
        ArgumentNullException.ThrowIfNull(tower);
        if (!_towers.Contains(tower))
            throw new ArgumentException("Cette tour ne fait pas partie de la partie.", nameof(tower));
        if (IsGameOver)
            throw new InvalidOperationException("La partie est terminée.");
    }

    public void StartWave()
    {
        if (!CanStartWave)
            throw new InvalidOperationException("Impossible de lancer une vague maintenant.");

        WaveNumber++;
        _currentWave = new Wave(_waves.GetWave(WaveNumber));
        _currentWaveCounted = false;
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

        foreach (Tower tower in _towers)
            tower.Update(dt, _enemies);

        RetirerSi(e => e.IsDead, e =>
        {
            Player.Earn(e.Reward);
            EnemiesKilled++;
        });


        RetirerSi(e => e.HasReachedBase, e => Player.TakeBaseDamage(e.BaseDamage));

        if (_currentWave != null && !_currentWaveCounted && !IsDefeat
            && _currentWave.IsFinishedSpawning && _enemies.Count == 0)
        {
            WavesCompleted++;
            _currentWaveCounted = true;
        }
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
