using System;
using System.Diagnostics;
using Avalonia.Threading;

namespace TowerDefense.App;

// game loop : timer UI + dt reel en secondes
public class GameLoop
{
    private readonly DispatcherTimer _timer;
    private readonly Stopwatch _stopwatch = new();
    private TimeSpan _lastTime;

    // dt en secondes
    public event Action<double>? Tick;

    public GameLoop()
    {
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) }; // ~60 fps
        _timer.Tick += OnTimerTick;
    }

    public void Start()
    {
        _lastTime = TimeSpan.Zero;
        _stopwatch.Restart();
        _timer.Start();
    }

    public void Stop()
    {
        _timer.Stop();
        _stopwatch.Stop();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        TimeSpan now = _stopwatch.Elapsed;
        double dt = (now - _lastTime).TotalSeconds;
        _lastTime = now;

        Tick?.Invoke(dt);
    }
}
