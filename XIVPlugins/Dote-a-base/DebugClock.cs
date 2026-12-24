#if DEBUG
using System;
using System.Globalization;

namespace DoteTracker;

/// <summary>
/// Debug builds only (compiled out of Release): a clock the season logic can be tested with, so a whole
/// Christmas season can be replayed in seconds. Driven by <c>/dotetracker debugdate</c>:
/// <list type="bullet">
/// <item><c>/dotetracker debugdate 2026-12-26T23:59:50</c>: sets the clock to that local time, and it keeps
/// running from there. Also clears the once-per-season marker, so a new season can be replayed.</item>
/// <item><c>/dotetracker debugdate off</c>: back to the real clock, restoring the style settings that the
/// first <c>debugdate</c> found, so testing leaves the saved configuration as it was.</item>
/// <item><c>/dotetracker debugdate</c>: shows the current state.</item>
/// </list>
/// </summary>
internal static class DebugClock
{
    private static TimeSpan? offset;
    private static (UiStyle Style, UiStyle Before, int Year, bool Auto)? saved;

    /// <summary>The local time the plugin should use: the real one, or the faked one.</summary>
    public static DateTime Now => offset is { } o ? DateTime.Now + o : DateTime.Now;

    /// <summary>Whether the clock is faked.</summary>
    public static bool Active => offset != null;

    /// <summary>Handles the arguments after <c>debugdate</c>. Returns the message to show.</summary>
    public static string Handle(Configuration config, string args)
    {
        args = args.Trim();
        if (args.Length == 0)
        {
            return Active ? $"Debug clock is {Now:yyyy-MM-dd HH:mm:ss}." : "Debug clock is off (real time).";
        }

        if (args.Equals("off", StringComparison.OrdinalIgnoreCase))
        {
            if (saved is { } s)
            {
                config.Style = s.Style;
                config.StyleBeforeSeason = s.Before;
                config.SeasonYearHandled = s.Year;
                config.AutoSeasonalStyle = s.Auto;
                config.Save();
            }

            offset = null;
            saved = null;
            return "Debug clock off; style settings restored.";
        }

        if (!DateTime.TryParse(args, CultureInfo.InvariantCulture, DateTimeStyles.None, out var fake))
        {
            return "Usage: /dotetracker debugdate <yyyy-MM-ddTHH:mm:ss> | off";
        }

        saved ??= (config.Style, config.StyleBeforeSeason, config.SeasonYearHandled, config.AutoSeasonalStyle);
        offset = fake - DateTime.Now;
        config.SeasonYearHandled = 0;
        config.Save();
        return $"Debug clock set to {fake:yyyy-MM-dd HH:mm:ss}, running from there. Marker cleared.";
    }
}
#endif
