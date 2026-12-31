using Dalamud.Configuration;

namespace DoteTracker;

/// <summary>Visual style of the plugin's own windows.</summary>
public enum UiStyle
{
    /// <summary>Whatever style Dalamud (and the player's theme) provides.</summary>
    Default = 0,

    /// <summary>"Strawberry Milk": the plugin's own fixed kawaii style.</summary>
    StrawberryMilk = 1,

    /// <summary>"Blackberry Milk": the dark variant of Strawberry Milk.</summary>
    BlackberryMilk = 2,

    /// <summary>"Hot Caramel Milk": the warm, medium-toned caramel-and-cocoa style.</summary>
    HotCaramelMilk = 3,

    /// <summary>
    /// "Santa's Mistletoe Milk": the Christmas style. Only offered, and only active, from 24 December 00:00 until
    /// 27 December 00:00 (local time), see <see cref="SeasonalStyle"/>. The value must never change: it is saved.
    /// </summary>
    SantasMistletoeMilk = 4,
}

public class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 0;

    /// <summary>Visual style of the plugin windows. Defaults to Strawberry Milk, also for existing configs.</summary>
    public UiStyle Style { get; set; } = UiStyle.StrawberryMilk;

    /// <summary>
    /// The style that was active before the seasonal (Christmas) style took over, and that comes back when the
    /// season ends. Never the seasonal style itself.
    /// </summary>
    public UiStyle StyleBeforeSeason { get; set; } = UiStyle.StrawberryMilk;

    /// <summary>
    /// The year in which the seasonal style was last switched on automatically (0 = never). Makes the automatic
    /// switch happen once per season, so a player who switches away is not switched back.
    /// </summary>
    public int SeasonYearHandled { get; set; } = 0;

    /// <summary>
    /// Whether a seasonal style is switched on automatically when its season starts. Switching back to the
    /// remembered style when the season ends always happens. Has no effect with the Default style.
    /// </summary>
    public bool AutoSeasonalStyle { get; set; } = true;

    public int LogSize { get; set; } = 100;

    /// <summary>Whether the Strawberry Milk style uses its own rounded font. Has no effect with the Default style.</summary>
    public bool UseCustomFont { get; set; } = true;

    /// <summary>Whether the main window was open when the plugin was last unloaded.</summary>
    public bool ShowUI { get; set; } = false;

    /// <summary>Maximum distance (in yalms) to include a player in the nearby list.</summary>
    public float ScanDistance { get; set; } = 50.0f;

    /// <summary>Whether to show players with no dotes in the list.</summary>
    public bool ShowNone { get; set; } = false;

    /// <summary>Whether to show mutual dotes in the list.</summary>
    public bool ShowMutual { get; set; } = true;

    /// <summary>Whether to show dotes from others in the list.</summary>
    public bool ShowDotedThem { get; set; } = true;

    /// <summary>Whether to show dotes to others in the list.</summary>
    public bool ShowDotedMe { get; set; } = true;

    /// <summary>Whether to show missed dotes in the list.</summary>
    public bool ShowMissed { get; set; } = true;

    /// <summary>Whether to sort the list by affiliation (party/friend) or by name.</summary>
    public bool SortByAffiliation { get; set; } = true;

    /// <summary>Seconds to wait after each dote of a "Dote all" run, before a small random extra.</summary>
    public float DoteAllDelaySeconds { get; set; } = 2.5f;

    /// <summary>Whether to show the missed dotes entry in the server info (DTR) bar.</summary>
    public bool ShowDtrEntry { get; set; } = true;

    public void Save() => Plugin.PluginInterface.SavePluginConfig(this);
}
