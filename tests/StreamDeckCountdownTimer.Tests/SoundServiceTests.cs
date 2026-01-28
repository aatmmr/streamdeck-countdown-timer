using StreamDeckCountdownTimer.Plugin.Services;
using Xunit;

namespace StreamDeckCountdownTimer.Tests;

/// <summary>
/// Unit tests for the SoundService class.
/// </summary>
public class SoundServiceTests
{
    [Fact]
    public void SetAlertSound_WithValidPath_ShouldNotThrow()
    {
        // Arrange
        var service = new SoundService();
        var soundPath = "path/to/alert.mp3";

        // Act & Assert
        var exception = Record.Exception(() => service.SetAlertSound(soundPath));
        Assert.Null(exception);
    }

    [Fact]
    public void SetAlertSound_WithNullPath_ShouldThrowArgumentException()
    {
        // Arrange
        var service = new SoundService();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => service.SetAlertSound(null!));
    }

    [Fact]
    public void SetAlertSound_WithEmptyPath_ShouldThrowArgumentException()
    {
        // Arrange
        var service = new SoundService();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => service.SetAlertSound(string.Empty));
    }

    [Fact]
    public void SetAlertSound_WithWhitespacePath_ShouldThrowArgumentException()
    {
        // Arrange
        var service = new SoundService();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => service.SetAlertSound("   "));
    }

    [Fact]
    public void PlayAlert_WithoutSettingSound_ShouldNotThrow()
    {
        // Arrange
        var service = new SoundService();

        // Act & Assert
        var exception = Record.Exception(() => service.PlayAlert());
        Assert.Null(exception);
    }

    [Fact]
    public void PlayAlert_WithSoundSet_ShouldNotThrow()
    {
        // Arrange
        var service = new SoundService();
        service.SetAlertSound("path/to/alert.mp3");

        // Act & Assert
        var exception = Record.Exception(() => service.PlayAlert());
        Assert.Null(exception);
    }
}
