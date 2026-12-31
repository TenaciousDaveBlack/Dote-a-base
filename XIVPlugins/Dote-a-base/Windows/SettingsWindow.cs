using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Windowing;
using DoteTracker.Utils;
using System;

namespace DoteTracker.Windows;

/// <summary>Small settings window. For now it only switches the visual style.</summary>
public sealed class SettingsWindow : Window
{
    private readonly Plugin plugin;

    private IDisposable? pushedFont;

    // Combo entries, in display order. The seasonal style is offered only in its season (see SeasonalStyle),
    // and always while it is the active style, so the combo can name what is selected.
    private static readonly (UiStyle Style, string Label)[] Styles =
    {
        (UiStyle.StrawberryMilk, "Strawberry Milk"),
        (UiStyle.BlackberryMilk, "Blackberry Milk"),
        (UiStyle.HotCaramelMilk, "Hot Caramel Milk"),
        (UiStyle.Default, "Use Dalamud's default (boooring!!)"),
    };

    private static readonly (UiStyle Style, string Label)[] StylesInSeason =
    {
        (SeasonalStyle.Style, "Santa's Mistletoe Milk"),
        (UiStyle.StrawberryMilk, "Strawberry Milk"),
        (UiStyle.BlackberryMilk, "Blackberry Milk"),
        (UiStyle.HotCaramelMilk, "Hot Caramel Milk"),
        (UiStyle.Default, "Use Dalamud's default (boooring!!)"),
    };

    public SettingsWindow(Plugin plugin)
        : base("Dote-a-base Settings###DoteTrackerSettings",
               ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.AlwaysAutoResize)
    {
        this.plugin = plugin;
    }

    // Only the font is handled here (the title bar is measured with it); colours and metrics come from the
    // single style scope around WindowSystem.Draw().
    public override void PreDraw()
    {
        pushedFont = plugin.StyleActive ? plugin.Font?.Push() : null;
    }

    public override void PostDraw()
    {
        pushedFont?.Dispose();
        pushedFont = null;
    }

    public override void Draw()
    {
        var current = plugin.Configuration.Style;
        var styles = SeasonalStyle.IsSeason(Plugin.Now) || current == SeasonalStyle.Style ? StylesInSeason : Styles;
        var currentLabel = "";
        foreach (var (style, label) in styles)
        {
            if (style == current)
            {
                currentLabel = label;
            }
        }

        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted("Style");
        ImGui.SameLine();
        ImGui.SetNextItemWidth(280 * ImGuiHelpers.GlobalScale);
        if (ImGui.BeginCombo("##Style", currentLabel))
        {
            foreach (var (style, label) in styles)
            {
                var selected = style == current;
                if (ImGui.Selectable(label, selected))
                {
                    SeasonalStyle.Select(plugin.Configuration, style);
                    plugin.Configuration.Save();
                }

                if (selected)
                {
                    ImGui.SetItemDefaultFocus();
                }
            }

            ImGui.EndCombo();
        }

        // The font belongs to the kawaii styles, so the option is greyed out for the Default style.
        var useFont = plugin.Configuration.UseCustomFont;
        var kawaiiActive = current != UiStyle.Default;
        if (!kawaiiActive)
        {
            ImGui.BeginDisabled();
        }

        if (ImGui.Checkbox("Use custom font", ref useFont))
        {
            plugin.Configuration.UseCustomFont = useFont;
            plugin.Configuration.Save();
        }

        if (!kawaiiActive)
        {
            ImGui.EndDisabled();
        }

        // Likewise for the seasonal switch, which has nothing to do with the Default style.
        var autoSeasonal = plugin.Configuration.AutoSeasonalStyle;
        if (!kawaiiActive)
        {
            ImGui.BeginDisabled();
        }

        if (ImGui.Checkbox("Auto-switch to seasonal themes", ref autoSeasonal))
        {
            SeasonalStyle.SetAutoSwitch(plugin.Configuration, autoSeasonal);
            plugin.Configuration.Save();
        }

        if (!kawaiiActive)
        {
            ImGui.EndDisabled();
        }

        // Not tied to a style, so never greyed out.
        var showDtrEntry = plugin.Configuration.ShowDtrEntry;
        if (ImGui.Checkbox("Show entry in the server info bar", ref showDtrEntry))
        {
            plugin.Configuration.ShowDtrEntry = showDtrEntry;
            plugin.Configuration.Save();
        }

        ImGui.Spacing();
        ImGui.Separator();
        ImGui.Spacing();

        DrawDoteAllDelay(kawaiiActive);

        ImGui.Spacing();
        ImGui.Separator();
        ImGui.Spacing();

        // Cleared only while Control is held, so a stray click cannot bring everybody back.
        var ignoredCount = plugin.DoteState.IgnoredCount;
        var clearClicked = kawaiiActive
            ? DoteTracker.Theme.KawaiiTheme.SoftButton("Clear ignorelist", ImGuiHelpers.GlobalScale)
            : ImGui.Button("Clear ignorelist");
        if (clearClicked && ImGui.GetIO().KeyCtrl)
        {
            plugin.DoteState.ClearIgnored();
        }

        if (ImGui.IsItemHovered())
        {
            ImGui.BeginTooltip();
            ImGui.TextUnformatted("Hold Control to clear the temporary ignorelist");
            ImGui.EndTooltip();
        }

        ImGui.SameLine();
        ImGui.PushTextWrapPos(ImGui.GetCursorPosX() + (260 * ImGuiHelpers.GlobalScale));
        ImGui.TextUnformatted(ignoredCount == 0
            ? "Hold Control in the list to hide a character for the rest of this session."
            : $"Hold Control in the list to hide a character for the rest of this session. Currently hidden: {ignoredCount}.");
        ImGui.PopTextWrapPos();

        ImGui.Spacing();
        var versionText = $"Dote-a-base version {Version}";
        var spare = ImGui.GetContentRegionAvail().X - ImGui.CalcTextSize(versionText).X;
        if (spare > 0f)
        {
            ImGui.SetCursorPosX(ImGui.GetCursorPosX() + (spare / 2f));
        }

        ImGui.TextDisabled(versionText);
#if DEBUG
        if (DebugClock.Active)
        {
            ImGui.TextColored(new System.Numerics.Vector4(1f, 0.6f, 0.2f, 1f), $"Debug clock: {DebugClock.Now:yyyy-MM-dd HH:mm:ss}");
        }
#endif
    }

    private void DrawDoteAllDelay(bool kawaiiActive)
    {
        const float min = DoteAllRunner.MinDelaySeconds;
        const float max = DoteAllRunner.MaxDelaySeconds;
        var delay = Math.Clamp(plugin.Configuration.DoteAllDelaySeconds, min, max);

        ImGui.TextUnformatted("Delay between individual dotes while doting all:");

        var width = ImGui.GetContentRegionAvail().X;
        bool changed;
        if (kawaiiActive)
        {
            changed = DoteTracker.Theme.KawaiiTheme.HeartSlider("##DoteAllDelay", ref delay, min, max, "%.1f s", width,
                ImGuiHelpers.GlobalScale);
        }
        else
        {
            ImGui.SetNextItemWidth(width);
            changed = ImGui.SliderFloat("##DoteAllDelay", ref delay, min, max, "%.1f s");
        }

        if (changed)
        {
            // Clamped because a value typed in with Control+click may be out of range.
            plugin.Configuration.DoteAllDelaySeconds = Math.Clamp(delay, min, max);
        }

        // Saved on release, not on every frame of a drag.
        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            plugin.Configuration.Save();
        }

        // Wrapped at the slider's width, so that the text does not widen the auto-sized window.
        ImGui.PushTextWrapPos(ImGui.GetCursorPosX() + width);
        ImGui.TextUnformatted("Hold Control to unhide the 'Dote all' button. Doting all can be stopped at any time.");
        ImGui.PopTextWrapPos();
    }

    // Read once: it comes from the assembly, which is stamped from <Version> in the project file.
    private static readonly string Version =
        typeof(SettingsWindow).Assembly.GetName().Version?.ToString() ?? "unknown";
}
