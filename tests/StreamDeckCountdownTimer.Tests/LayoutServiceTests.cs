using StreamDeckCountdownTimer.Plugin.Services;
using Xunit;

namespace StreamDeckCountdownTimer.Tests;

/// <summary>
/// Unit tests for the LayoutService class.
/// </summary>
public class LayoutServiceTests
{
    [Fact]
    public void GetAvailableLayouts_ShouldReturnNonEmptyCollection()
    {
        // Arrange
        var service = new LayoutService();

        // Act
        var layouts = service.GetAvailableLayouts();

        // Assert
        Assert.NotNull(layouts);
        Assert.NotEmpty(layouts);
    }

    [Fact]
    public void GetAvailableLayouts_ShouldContainDefaultLayout()
    {
        // Arrange
        var service = new LayoutService();

        // Act
        var layouts = service.GetAvailableLayouts();

        // Assert
        Assert.Contains("Default", layouts);
    }

    [Fact]
    public void ApplyLayout_WithValidLayoutName_ShouldReturnLayoutConfig()
    {
        // Arrange
        var service = new LayoutService();

        // Act
        var layout = service.ApplyLayout("Default");

        // Assert
        Assert.NotNull(layout);
        Assert.Equal("Default", layout.LayoutName);
    }

    [Fact]
    public void ApplyLayout_WithInvalidLayoutName_ShouldReturnDefaultLayout()
    {
        // Arrange
        var service = new LayoutService();

        // Act
        var layout = service.ApplyLayout("NonExistentLayout");

        // Assert
        Assert.NotNull(layout);
        Assert.Equal("Default", layout.LayoutName);
    }

    [Fact]
    public void ApplyLayout_WithNullLayoutName_ShouldThrowArgumentException()
    {
        // Arrange
        var service = new LayoutService();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => service.ApplyLayout(null!));
    }

    [Fact]
    public void ApplyLayout_WithEmptyLayoutName_ShouldThrowArgumentException()
    {
        // Arrange
        var service = new LayoutService();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => service.ApplyLayout(string.Empty));
    }

    [Fact]
    public void ApplyLayout_WithWhitespaceLayoutName_ShouldThrowArgumentException()
    {
        // Arrange
        var service = new LayoutService();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => service.ApplyLayout("   "));
    }

    [Fact]
    public void ApplyLayout_DarkLayout_ShouldReturnCorrectConfig()
    {
        // Arrange
        var service = new LayoutService();

        // Act
        var layout = service.ApplyLayout("Dark");

        // Assert
        Assert.NotNull(layout);
        Assert.Equal("Dark", layout.LayoutName);
        Assert.Equal("#1a1a1a", layout.BackgroundColor);
        Assert.Equal("#e0e0e0", layout.TextColor);
    }

    [Fact]
    public void ApplyLayout_LightLayout_ShouldReturnCorrectConfig()
    {
        // Arrange
        var service = new LayoutService();

        // Act
        var layout = service.ApplyLayout("Light");

        // Assert
        Assert.NotNull(layout);
        Assert.Equal("Light", layout.LayoutName);
        Assert.Equal("#ffffff", layout.BackgroundColor);
        Assert.Equal("#000000", layout.TextColor);
    }

    [Fact]
    public void ApplyLayout_BlueLayout_ShouldReturnCorrectConfig()
    {
        // Arrange
        var service = new LayoutService();

        // Act
        var layout = service.ApplyLayout("Blue");

        // Assert
        Assert.NotNull(layout);
        Assert.Equal("Blue", layout.LayoutName);
        Assert.Equal("#1e3a5f", layout.BackgroundColor);
        Assert.Equal("#87ceeb", layout.TextColor);
    }
}
