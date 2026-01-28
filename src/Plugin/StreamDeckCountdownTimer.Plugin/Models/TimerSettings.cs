namespace StreamDeckCountdownTimer.Plugin.Models;

/// <summary>
/// Configuration model for timer settings.
/// </summary>
public class TimerSettings
{
    /// <summary>
    /// Gets or sets the duration of the countdown timer.
    /// Maximum allowed duration is 48 hours.
    /// </summary>
    public TimeSpan Duration { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether sound alerts are enabled.
    /// </summary>
    public bool SoundAlertEnabled { get; set; }

    /// <summary>
    /// Gets or sets the name of the selected layout.
    /// </summary>
    public string SelectedLayout { get; set; } = "Default";

    /// <summary>
    /// Initializes a new instance of the <see cref="TimerSettings"/> class.
    /// </summary>
    public TimerSettings()
    {
        Duration = TimeSpan.FromMinutes(5);
        SoundAlertEnabled = true;
    }
}
