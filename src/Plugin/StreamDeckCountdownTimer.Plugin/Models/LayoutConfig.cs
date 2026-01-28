namespace StreamDeckCountdownTimer.Plugin.Models;

/// <summary>
/// Configuration model for layout customization.
/// </summary>
public class LayoutConfig
{
    /// <summary>
    /// Gets or sets the name of the layout.
    /// </summary>
    public string LayoutName { get; set; } = "Default";

    /// <summary>
    /// Gets or sets the background color in hexadecimal format.
    /// </summary>
    public string BackgroundColor { get; set; } = "#000000";

    /// <summary>
    /// Gets or sets the text color in hexadecimal format.
    /// </summary>
    public string TextColor { get; set; } = "#FFFFFF";

    /// <summary>
    /// Gets or sets the font size for the timer display.
    /// </summary>
    public int FontSize { get; set; } = 24;
}
