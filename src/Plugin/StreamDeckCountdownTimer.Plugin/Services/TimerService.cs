namespace StreamDeckCountdownTimer.Plugin.Services;

/// <summary>
/// Interface for timer service operations.
/// </summary>
public interface ITimerService
{
    /// <summary>
    /// Gets the maximum allowed duration for the timer (48 hours).
    /// </summary>
    TimeSpan MaxDuration { get; }

    /// <summary>
    /// Gets the current remaining time.
    /// </summary>
    TimeSpan RemainingTime { get; }

    /// <summary>
    /// Gets a value indicating whether the timer is currently running.
    /// </summary>
    bool IsRunning { get; }

    /// <summary>
    /// Event raised when the timer ticks (every second).
    /// </summary>
    event EventHandler<TimeSpan>? OnTick;

    /// <summary>
    /// Event raised when the timer completes.
    /// </summary>
    event EventHandler? OnComplete;

    /// <summary>
    /// Starts the countdown timer.
    /// </summary>
    void Start();

    /// <summary>
    /// Stops the countdown timer.
    /// </summary>
    void Stop();

    /// <summary>
    /// Resets the timer to its initial duration.
    /// </summary>
    void Reset();

    /// <summary>
    /// Adjusts the timer by adding or subtracting seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to adjust (positive or negative).</param>
    void AdjustTime(int seconds);

    /// <summary>
    /// Sets the initial duration for the timer.
    /// </summary>
    /// <param name="duration">The duration to set.</param>
    void SetDuration(TimeSpan duration);
}

/// <summary>
/// Implementation of the timer service.
/// </summary>
public class TimerService : ITimerService
{
    private TimeSpan _initialDuration;
    private TimeSpan _remainingTime;
    private Timer? _timer;

    /// <inheritdoc/>
    public TimeSpan MaxDuration { get; } = TimeSpan.FromHours(48);

    /// <inheritdoc/>
    public TimeSpan RemainingTime => _remainingTime;

    /// <inheritdoc/>
    public bool IsRunning { get; private set; }

    /// <inheritdoc/>
    public event EventHandler<TimeSpan>? OnTick;

    /// <inheritdoc/>
    public event EventHandler? OnComplete;

    /// <summary>
    /// Initializes a new instance of the <see cref="TimerService"/> class.
    /// </summary>
    public TimerService()
    {
        _initialDuration = TimeSpan.FromMinutes(5);
        _remainingTime = _initialDuration;
    }

    /// <inheritdoc/>
    public void Start()
    {
        if (IsRunning || _remainingTime <= TimeSpan.Zero)
        {
            return;
        }

        IsRunning = true;
        _timer = new Timer(Tick, null, TimeSpan.Zero, TimeSpan.FromSeconds(1));
    }

    /// <inheritdoc/>
    public void Stop()
    {
        if (!IsRunning)
        {
            return;
        }

        IsRunning = false;
        _timer?.Dispose();
        _timer = null;
    }

    /// <inheritdoc/>
    public void Reset()
    {
        Stop();
        _remainingTime = _initialDuration;
        OnTick?.Invoke(this, _remainingTime);
    }

    /// <inheritdoc/>
    public void AdjustTime(int seconds)
    {
        var newTime = _remainingTime.Add(TimeSpan.FromSeconds(seconds));
        
        // Ensure time doesn't go negative or exceed max duration
        if (newTime < TimeSpan.Zero)
        {
            newTime = TimeSpan.Zero;
        }
        else if (newTime > MaxDuration)
        {
            newTime = MaxDuration;
        }

        _remainingTime = newTime;
        OnTick?.Invoke(this, _remainingTime);
    }

    /// <inheritdoc/>
    public void SetDuration(TimeSpan duration)
    {
        if (duration > MaxDuration)
        {
            duration = MaxDuration;
        }
        else if (duration < TimeSpan.Zero)
        {
            duration = TimeSpan.Zero;
        }

        _initialDuration = duration;
        _remainingTime = duration;
        OnTick?.Invoke(this, _remainingTime);
    }

    private void Tick(object? state)
    {
        if (!IsRunning)
        {
            return;
        }

        _remainingTime = _remainingTime.Subtract(TimeSpan.FromSeconds(1));

        OnTick?.Invoke(this, _remainingTime);

        if (_remainingTime <= TimeSpan.Zero)
        {
            Stop();
            OnComplete?.Invoke(this, EventArgs.Empty);
        }
    }
}
