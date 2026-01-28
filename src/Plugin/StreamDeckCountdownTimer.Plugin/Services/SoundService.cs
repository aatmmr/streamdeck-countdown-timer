namespace StreamDeckCountdownTimer.Plugin.Services;

/// <summary>
/// Interface for sound alert service operations.
/// </summary>
public interface ISoundService
{
    /// <summary>
    /// Plays the configured alert sound.
    /// </summary>
    void PlayAlert();

    /// <summary>
    /// Sets the path to the alert sound file.
    /// </summary>
    /// <param name="path">The file path to the sound file.</param>
    void SetAlertSound(string path);
}

/// <summary>
/// Implementation of the sound alert service.
/// </summary>
public class SoundService : ISoundService
{
    private string _alertSoundPath = string.Empty;

    /// <inheritdoc/>
    public void PlayAlert()
    {
        if (string.IsNullOrEmpty(_alertSoundPath))
        {
            // TODO: Implement default alert sound
            return;
        }

        // TODO: Implement sound playback
        // This will be implemented with actual audio library later
    }

    /// <inheritdoc/>
    public void SetAlertSound(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Sound path cannot be null or empty.", nameof(path));
        }

        // TODO: Validate file exists and is a valid audio format
        _alertSoundPath = path;
    }
}
