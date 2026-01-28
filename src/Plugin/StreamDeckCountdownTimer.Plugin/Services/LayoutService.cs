using StreamDeckCountdownTimer.Plugin.Models;

namespace StreamDeckCountdownTimer.Plugin.Services;

/// <summary>
/// Interface for layout management service operations.
/// </summary>
public interface ILayoutService
{
    /// <summary>
    /// Gets the list of available layouts.
    /// </summary>
    /// <returns>A collection of available layout names.</returns>
    IEnumerable<string> GetAvailableLayouts();

    /// <summary>
    /// Applies a layout by name.
    /// </summary>
    /// <param name="layoutName">The name of the layout to apply.</param>
    /// <returns>The layout configuration.</returns>
    LayoutConfig ApplyLayout(string layoutName);
}

/// <summary>
/// Implementation of the layout management service.
/// </summary>
public class LayoutService : ILayoutService
{
    private readonly Dictionary<string, LayoutConfig> _layouts;

    /// <summary>
    /// Initializes a new instance of the <see cref="LayoutService"/> class.
    /// </summary>
    public LayoutService()
    {
        // Initialize with default layouts
        _layouts = new Dictionary<string, LayoutConfig>
        {
            ["Default"] = new LayoutConfig
            {
                LayoutName = "Default",
                BackgroundColor = "#000000",
                TextColor = "#FFFFFF",
                FontSize = 24
            },
            ["Dark"] = new LayoutConfig
            {
                LayoutName = "Dark",
                BackgroundColor = "#1a1a1a",
                TextColor = "#e0e0e0",
                FontSize = 22
            },
            ["Light"] = new LayoutConfig
            {
                LayoutName = "Light",
                BackgroundColor = "#ffffff",
                TextColor = "#000000",
                FontSize = 24
            },
            ["Blue"] = new LayoutConfig
            {
                LayoutName = "Blue",
                BackgroundColor = "#1e3a5f",
                TextColor = "#87ceeb",
                FontSize = 26
            }
        };
    }

    /// <inheritdoc/>
    public IEnumerable<string> GetAvailableLayouts()
    {
        return _layouts.Keys;
    }

    /// <inheritdoc/>
    public LayoutConfig ApplyLayout(string layoutName)
    {
        if (string.IsNullOrWhiteSpace(layoutName))
        {
            throw new ArgumentException("Layout name cannot be null or empty.", nameof(layoutName));
        }

        if (!_layouts.TryGetValue(layoutName, out var layout))
        {
            // Return default layout if requested layout not found
            layout = _layouts["Default"];
        }

        return layout;
    }
}
