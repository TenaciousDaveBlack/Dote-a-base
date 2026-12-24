using System;

namespace DoteTracker;

/// <summary>
/// Rules for the Christmas style, "Santa's Mistletoe Milk". It exists all year, but is only offered, and only
/// active, from 24 December 00:00 until 27 December 00:00 in the player's local time, every year.
/// <para>
/// All times passed in are local times (<see cref="DateTime.Now"/>). The season is decided by calendar month
/// and day, so daylight saving time cannot shift its edges.
/// </para>
/// </summary>
internal static class SeasonalStyle
{
    /// <summary>The seasonal style.</summary>
    public const UiStyle Style = UiStyle.SantasMistletoeMilk;

    /// <summary>First day of the season, 00:00 local time.</summary>
    private const int FirstDay = 24;

    /// <summary>Last day of the season; the season ends at 00:00 on the day after it (27 December).</summary>
    private const int LastDay = 26;

    /// <summary>Whether the seasonal style is available at the given local time.</summary>
    public static bool IsSeason(DateTime localNow) => localNow.Month == 12 && localNow.Day >= FirstDay && localNow.Day <= LastDay;

    /// <summary>
    /// Brings the configuration in line with the date. Call it once at plugin start and then regularly (every
    /// frame is fine, it is cheap), before the style is read. Returns true if the configuration changed and
    /// should be saved.
    /// <list type="bullet">
    /// <item>In season, once per year, and only with <see cref="Configuration.AutoSeasonalStyle"/> on: switch to
    /// the seasonal style and remember the previous one, unless the player uses the plain Dalamud look
    /// (<see cref="UiStyle.Default"/>), which is never touched. Later in the same season the player's own
    /// choices are left alone.</item>
    /// <item>Out of season, with the seasonal style still active: go back to the remembered style, whatever the
    /// setting says. This also covers a plugin that was not running at the end of the season.</item>
    /// </list>
    /// </summary>
    public static bool Apply(Configuration config, DateTime localNow)
    {
        var changed = false;

        if (IsSeason(localNow))
        {
            // With the setting off nothing is marked either: switching it on later in the season then takes effect.
            if (config.AutoSeasonalStyle && config.SeasonYearHandled != localNow.Year)
            {
                config.SeasonYearHandled = localNow.Year;
                changed = true;

                if (config.Style != UiStyle.Default && config.Style != Style)
                {
                    config.StyleBeforeSeason = config.Style;
                    config.Style = Style;
                }
            }
        }
        else if (config.Style == Style)
        {
            config.Style = Restore(config.StyleBeforeSeason);
            changed = true;
        }

        return changed;
    }

    /// <summary>
    /// Records that the player changed the "Auto-switch to seasonal themes" setting. Switching it on is a request
    /// to follow the season, so the once-per-season marker is cleared: if it is season now, the next
    /// <see cref="Apply"/> switches to the seasonal style (unless the player uses the Default style).
    /// </summary>
    public static void SetAutoSwitch(Configuration config, bool enabled)
    {
        config.AutoSeasonalStyle = enabled;
        if (enabled)
        {
            config.SeasonYearHandled = 0;
        }
    }

    /// <summary>
    /// Records a style the player picked by hand. Picking the seasonal style remembers what was active before,
    /// so that the season's end can go back to it.
    /// </summary>
    public static void Select(Configuration config, UiStyle style)
    {
        if (style == Style && config.Style != Style)
        {
            config.StyleBeforeSeason = config.Style;
        }

        config.Style = style;
    }

    /// <summary>
    /// The style to return to: the remembered one, unless it is missing, unknown, or the seasonal style itself
    /// (which would just come back to where we started). Then Strawberry Milk, the plugin's default.
    /// </summary>
    private static UiStyle Restore(UiStyle remembered)
        => Enum.IsDefined(remembered) && remembered != Style ? remembered : UiStyle.StrawberryMilk;
}
