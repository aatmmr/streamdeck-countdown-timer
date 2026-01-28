using StreamDeckCountdownTimer.Plugin.Services;
using Xunit;

namespace StreamDeckCountdownTimer.Tests;

/// <summary>
/// Unit tests for the TimerService class.
/// </summary>
public class TimerServiceTests
{
    [Fact]
    public void Constructor_ShouldInitializeWithDefaultDuration()
    {
        // Arrange & Act
        var service = new TimerService();

        // Assert
        Assert.False(service.IsRunning);
        Assert.Equal(TimeSpan.FromMinutes(5), service.RemainingTime);
    }

    [Fact]
    public void MaxDuration_ShouldBe48Hours()
    {
        // Arrange & Act
        var service = new TimerService();

        // Assert
        Assert.Equal(TimeSpan.FromHours(48), service.MaxDuration);
    }

    [Fact]
    public void SetDuration_ShouldUpdateRemainingTime()
    {
        // Arrange
        var service = new TimerService();
        var duration = TimeSpan.FromMinutes(10);

        // Act
        service.SetDuration(duration);

        // Assert
        Assert.Equal(duration, service.RemainingTime);
    }

    [Fact]
    public void SetDuration_WhenExceedsMaxDuration_ShouldClampToMaxDuration()
    {
        // Arrange
        var service = new TimerService();
        var excessiveDuration = TimeSpan.FromHours(100);

        // Act
        service.SetDuration(excessiveDuration);

        // Assert
        Assert.Equal(service.MaxDuration, service.RemainingTime);
    }

    [Fact]
    public void Start_ShouldSetIsRunningToTrue()
    {
        // Arrange
        var service = new TimerService();
        service.SetDuration(TimeSpan.FromSeconds(10));

        // Act
        service.Start();

        // Assert
        Assert.True(service.IsRunning);

        // Cleanup
        service.Stop();
    }

    [Fact]
    public void Stop_ShouldSetIsRunningToFalse()
    {
        // Arrange
        var service = new TimerService();
        service.SetDuration(TimeSpan.FromSeconds(10));
        service.Start();

        // Act
        service.Stop();

        // Assert
        Assert.False(service.IsRunning);
    }

    [Fact]
    public void Reset_ShouldRestoreInitialDuration()
    {
        // Arrange
        var service = new TimerService();
        var initialDuration = TimeSpan.FromMinutes(10);
        service.SetDuration(initialDuration);
        service.AdjustTime(-60); // Subtract 60 seconds

        // Act
        service.Reset();

        // Assert
        Assert.Equal(initialDuration, service.RemainingTime);
        Assert.False(service.IsRunning);
    }

    [Fact]
    public void AdjustTime_ShouldAddSeconds()
    {
        // Arrange
        var service = new TimerService();
        service.SetDuration(TimeSpan.FromMinutes(5));
        var initialTime = service.RemainingTime;

        // Act
        service.AdjustTime(30);

        // Assert
        Assert.Equal(initialTime.Add(TimeSpan.FromSeconds(30)), service.RemainingTime);
    }

    [Fact]
    public void AdjustTime_ShouldSubtractSeconds()
    {
        // Arrange
        var service = new TimerService();
        service.SetDuration(TimeSpan.FromMinutes(5));
        var initialTime = service.RemainingTime;

        // Act
        service.AdjustTime(-30);

        // Assert
        Assert.Equal(initialTime.Subtract(TimeSpan.FromSeconds(30)), service.RemainingTime);
    }

    [Fact]
    public void AdjustTime_WhenResultIsNegative_ShouldClampToZero()
    {
        // Arrange
        var service = new TimerService();
        service.SetDuration(TimeSpan.FromSeconds(10));

        // Act
        service.AdjustTime(-60);

        // Assert
        Assert.Equal(TimeSpan.Zero, service.RemainingTime);
    }

    [Fact]
    public void AdjustTime_WhenResultExceedsMaxDuration_ShouldClampToMaxDuration()
    {
        // Arrange
        var service = new TimerService();
        service.SetDuration(TimeSpan.FromHours(47));

        // Act
        service.AdjustTime((int)TimeSpan.FromHours(10).TotalSeconds);

        // Assert
        Assert.Equal(service.MaxDuration, service.RemainingTime);
    }

    [Fact]
    public void OnTick_ShouldBeRaisedWhenTimerTicks()
    {
        // Arrange
        var service = new TimerService();
        service.SetDuration(TimeSpan.FromSeconds(2));
        var tickRaised = false;

        service.OnTick += (sender, time) =>
        {
            tickRaised = true;
        };

        // Act
        service.Start();
        Thread.Sleep(1500); // Wait for at least one tick

        // Assert
        Assert.True(tickRaised);

        // Cleanup
        service.Stop();
    }

    [Fact]
    public void OnComplete_ShouldBeRaisedWhenTimerCompletes()
    {
        // Arrange
        var service = new TimerService();
        service.SetDuration(TimeSpan.FromSeconds(1));
        var completeRaised = false;

        service.OnComplete += (sender, args) =>
        {
            completeRaised = true;
        };

        // Act
        service.Start();
        Thread.Sleep(1500); // Wait for timer to complete

        // Assert
        Assert.True(completeRaised);
        Assert.False(service.IsRunning);
    }
}
