using StreamDeckCountdownTimer.Plugin.Services;
using StreamDeckCountdownTimer.Plugin.Models;

namespace StreamDeckCountdownTimer.Plugin.Actions;

/// <summary>
/// Main action handler for countdown timer functionality.
/// Handles dial rotation and press events from Stream Deck.
/// </summary>
public class CountdownAction
{
    private readonly ITimerService _timerService;
    private readonly ISoundService _soundService;
    private readonly ILayoutService _layoutService;
    private TimerSettings _settings;

    /// <summary>
    /// Initializes a new instance of the <see cref="CountdownAction"/> class.
    /// </summary>
    /// <param name="timerService">The timer service instance.</param>
    /// <param name="soundService">The sound service instance.</param>
    /// <param name="layoutService">The layout service instance.</param>
    public CountdownAction(
        ITimerService timerService,
        ISoundService soundService,
        ILayoutService layoutService)
    {
        _timerService = timerService ?? throw new ArgumentNullException(nameof(timerService));
        _soundService = soundService ?? throw new ArgumentNullException(nameof(soundService));
        _layoutService = layoutService ?? throw new ArgumentNullException(nameof(layoutService));
        _settings = new TimerSettings();

        // Subscribe to timer events
        _timerService.OnTick += OnTimerTick;
        _timerService.OnComplete += OnTimerComplete;
    }

    /// <summary>
    /// Handles dial rotation events to adjust the timer.
    /// </summary>
    /// <param name="ticks">The number of ticks rotated (positive or negative).</param>
    public void OnDialRotate(int ticks)
    {
        // Each tick adjusts by 10 seconds
        int seconds = ticks * 10;
        _timerService.AdjustTime(seconds);
        
        // TODO: Update Stream Deck display
        UpdateDisplay();
    }

    /// <summary>
    /// Handles dial press events to start/stop the timer.
    /// </summary>
    public void OnDialPress()
    {
        if (_timerService.IsRunning)
        {
            _timerService.Stop();
        }
        else
        {
            _timerService.Start();
        }

        // TODO: Update Stream Deck display
        UpdateDisplay();
    }

    /// <summary>
    /// Handles dial touch events to reset the timer.
    /// </summary>
    public void OnDialTouch()
    {
        _timerService.Reset();
        
        // TODO: Update Stream Deck display
        UpdateDisplay();
    }

    /// <summary>
    /// Updates the timer settings.
    /// </summary>
    /// <param name="settings">The new timer settings.</param>
    public void UpdateSettings(TimerSettings settings)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _timerService.SetDuration(_settings.Duration);

        if (!string.IsNullOrEmpty(_settings.SelectedLayout))
        {
            var layout = _layoutService.ApplyLayout(_settings.SelectedLayout);
            // TODO: Apply layout to display
        }

        UpdateDisplay();
    }

    private void OnTimerTick(object? sender, TimeSpan remainingTime)
    {
        // TODO: Update Stream Deck display with remaining time
        UpdateDisplay();
    }

    private void OnTimerComplete(object? sender, EventArgs e)
    {
        if (_settings.SoundAlertEnabled)
        {
            _soundService.PlayAlert();
        }

        // TODO: Update Stream Deck display to show completion
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        // TODO: Implement display update logic
        // This will send updates to the Stream Deck via WebSocket
    }
}
