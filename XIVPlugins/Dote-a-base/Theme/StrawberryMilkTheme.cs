using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;

namespace DoteTracker.Theme;

/// <summary>
/// "Strawberry Milk": palette, window style and hand-drawn widgets for Dote-a-base.
/// Pushed as one scope around the plugin's WindowSystem.Draw(); the user's Dalamud style is left alone.
/// </summary>
public static class StrawberryMilkTheme
{
    // -------------------------------------------------------------------------
    // Palette. The comments double as usage notes in the design spec.
    // -------------------------------------------------------------------------

    // Grounds
    public static readonly Vector4 Milk          = Hex("#FFF5F9"); // Window background, buttons, slider track, legend strip.
    public static readonly Vector4 Cream         = Hex("#FFFBFD"); // Table background and rows with no dotes yet.
    public static readonly Vector4 Sherbet       = Hex("#FFD9E8"); // Control panel base, under the gingham.
    public static readonly Vector4 Gingham       = Hex("#FFC6DC"); // Gingham stripes on the control panel.
    public static readonly Vector4 GinghamCross  = Hex("#FFB3D0"); // Where gingham stripes cross. Also the table header and slider fill.
    public static readonly Vector4 Bubblegum     = Hex("#FF8FBC"); // Title bar and window ears.
    // Ink and edges
    public static readonly Vector4 Plum          = Hex("#4A1F35"); // All neutral text, on every ground.
    public static readonly Vector4 Mauve         = Hex("#7D4A62"); // Text and edges of switched-off filters, helper text.
    public static readonly Vector4 Raspberry     = Hex("#D11F68"); // Window frame, control borders, focus ring, primary dote button.
    public static readonly Vector4 RaspberryDeep = Hex("#A81450"); // Hovered or pressed primary button, and the lip under it.
    public static readonly Vector4 HeartGrab     = Hex("#FF6FA6"); // Heart on the slider, outlined in milk so the value text stays readable over it.
    public static readonly Vector4 Lace          = Hex("#F5B5CE"); // Decorative table lines and lace dots only. Never a control edge.
    public static readonly Vector4 OnRaspberry   = Hex("#FFFFFF"); // Hearts and symbols on raspberry and state badges.
    // Dote states: badge fill and name text
    public static readonly Vector4 Mutual        = Hex("#6A35C9"); // Mutual: grape. Badge symbol: full heart.
    public static readonly Vector4 IDoted        = Hex("#0A6E4E"); // I doted: melon-rind green. Badge symbol: arrow going out.
    public static readonly Vector4 DotedMe       = Hex("#C4124F"); // Doted me: strawberry. Badge symbol: arrow coming in.
    public static readonly Vector4 None          = Hex("#5E4552"); // None: cocoa. Badge symbol: hollow heart.
    public static readonly Vector4 Missed        = Hex("#85506A"); // Missed: dusty rose. Badge symbol: broken heart.
    // Row tints, one per state
    public static readonly Vector4 MutualTint    = Hex("#EBDFFF"); // Row tint for mutual dotes.
    public static readonly Vector4 IDotedTint    = Hex("#D9F6E8"); // Row tint for people I doted.
    public static readonly Vector4 DotedMeTint   = Hex("#FFDDE7"); // Row tint for people still waiting for a dote back.
    public static readonly Vector4 MissedTint    = Hex("#F4E8EE"); // Row tint for people who doted me and left.
    // Affiliation
    public static readonly Vector4 Party         = Hex("#00618F"); // Party member name and badge, while they have no dote state.
    public static readonly Vector4 Friend        = Hex("#9A4300"); // Friend name and badge, while they have no dote state.

    // -------------------------------------------------------------------------
    // Window style
    // -------------------------------------------------------------------------

    // Every ImGuiCol slot is listed on purpose, including those the plugin does not use yet: a slot left out
    // would take the player's Dalamud theme the moment a widget using it is added.
    private static readonly (ImGuiCol Slot, Vector4 Colour)[] Colours =
    {
        (ImGuiCol.Text, Plum),
        (ImGuiCol.TextDisabled, Mauve),
        (ImGuiCol.WindowBg, Milk),
        (ImGuiCol.ChildBg, Cream),
        (ImGuiCol.PopupBg, Cream),

        (ImGuiCol.Border, Raspberry),
        (ImGuiCol.BorderShadow, Clear),

        (ImGuiCol.FrameBg, Milk),
        (ImGuiCol.FrameBgHovered, Sherbet),
        (ImGuiCol.FrameBgActive, Sherbet),

        (ImGuiCol.TitleBg, Bubblegum),
        (ImGuiCol.TitleBgActive, Bubblegum),
        (ImGuiCol.TitleBgCollapsed, Bubblegum),
        (ImGuiCol.MenuBarBg, Milk),

        (ImGuiCol.ScrollbarBg, Sherbet),
        (ImGuiCol.ScrollbarGrab, Raspberry),
        (ImGuiCol.ScrollbarGrabHovered, RaspberryDeep),
        (ImGuiCol.ScrollbarGrabActive, RaspberryDeep),

        (ImGuiCol.CheckMark, Raspberry),
        (ImGuiCol.SliderGrab, HeartGrab),
        (ImGuiCol.SliderGrabActive, HeartGrab),

        (ImGuiCol.Button, Milk),
        (ImGuiCol.ButtonHovered, Sherbet),
        (ImGuiCol.ButtonActive, GinghamCross),

        (ImGuiCol.Header, GinghamCross),
        (ImGuiCol.HeaderHovered, Gingham),
        (ImGuiCol.HeaderActive, Bubblegum),

        (ImGuiCol.Separator, Lace),
        (ImGuiCol.SeparatorHovered, Raspberry),
        (ImGuiCol.SeparatorActive, RaspberryDeep),
        (ImGuiCol.ResizeGrip, HeartGrab),
        (ImGuiCol.ResizeGripHovered, Raspberry),
        (ImGuiCol.ResizeGripActive, RaspberryDeep),

        (ImGuiCol.Tab, Sherbet),
        (ImGuiCol.TabHovered, Gingham),
        (ImGuiCol.TabActive, GinghamCross),
        (ImGuiCol.TabUnfocused, Sherbet),
        (ImGuiCol.TabUnfocusedActive, Gingham),

        (ImGuiCol.PlotLines, Raspberry),
        (ImGuiCol.PlotLinesHovered, RaspberryDeep),
        (ImGuiCol.PlotHistogram, HeartGrab),
        (ImGuiCol.PlotHistogramHovered, Raspberry),

        (ImGuiCol.TableHeaderBg, GinghamCross),
        (ImGuiCol.TableBorderStrong, Lace),
        (ImGuiCol.TableBorderLight, Lace),
        (ImGuiCol.TableRowBg, Cream),
        (ImGuiCol.TableRowBgAlt, Cream),

        (ImGuiCol.TextSelectedBg, Gingham with { W = 0.6f }),
        (ImGuiCol.DragDropTarget, Raspberry),
        (ImGuiCol.NavHighlight, Raspberry),
        (ImGuiCol.NavWindowingHighlight, Raspberry with { W = 0.7f }),
        (ImGuiCol.NavWindowingDimBg, Plum with { W = 0.3f }),
        (ImGuiCol.ModalWindowDimBg, Plum with { W = 0.4f }),
    };

    // Factors: not scaled.
    private static readonly (ImGuiStyleVar Target, float Value)[] UnscaledFloats =
    {
        (ImGuiStyleVar.Alpha, 1f),
        (ImGuiStyleVar.DisabledAlpha, 0.6f),
    };

    // Pixels at scale 1: multiplied by ImGuiHelpers.GlobalScale in Push().
    private static readonly (ImGuiStyleVar Target, float Value)[] Floats =
    {
        (ImGuiStyleVar.WindowRounding, 16f),    (ImGuiStyleVar.WindowBorderSize, 3f),
        (ImGuiStyleVar.ChildRounding, 12f),     (ImGuiStyleVar.ChildBorderSize, 0f),
        (ImGuiStyleVar.PopupRounding, 10f),     (ImGuiStyleVar.PopupBorderSize, 2f),
        (ImGuiStyleVar.FrameRounding, 12f),     (ImGuiStyleVar.FrameBorderSize, 0f),
        (ImGuiStyleVar.ScrollbarRounding, 12f), (ImGuiStyleVar.GrabRounding, 12f),
        (ImGuiStyleVar.TabRounding, 8f),
        (ImGuiStyleVar.ScrollbarSize, 12f),     (ImGuiStyleVar.GrabMinSize, 24f),
        (ImGuiStyleVar.IndentSpacing, 21f),
    };

    private static readonly (ImGuiStyleVar Target, Vector2 Value)[] Vectors =
    {
        (ImGuiStyleVar.WindowPadding, new Vector2(10f, 9f)),
        (ImGuiStyleVar.FramePadding, new Vector2(9f, 4f)),
        (ImGuiStyleVar.ItemSpacing, new Vector2(7f, 7f)),
        // ItemInnerSpacing.X also positions Dalamud's custom title bar buttons (the cogwheel). Dalamud puts the
        // first one N * (ItemInnerSpacing.X + font size) from the right edge, where N is the number of ImGui's own
        // title bar buttons (close, plus collapse if the player's style puts it on the right), while ImGui puts
        // those icons at FramePadding.X + N * font size. So the gap between them is N * ItemInnerSpacing.X -
        // FramePadding.X: with FramePadding.X = 9, a value of 7 gives 5px for N = 2 and -2px for N = 1.
        // Raising it widens the gap by N times as much; do not change it without checking the title bar.
        (ImGuiStyleVar.ItemInnerSpacing, new Vector2(7f, 4f)),
        (ImGuiStyleVar.CellPadding, new Vector2(6f, 3f)),
    };

    // Ratios: not scaled.
    private static readonly (ImGuiStyleVar Target, Vector2 Value)[] Alignments =
    {
        (ImGuiStyleVar.WindowTitleAlign, new Vector2(0f, 0.5f)),
        (ImGuiStyleVar.ButtonTextAlign, new Vector2(0.5f, 0.5f)),
        (ImGuiStyleVar.SelectableTextAlign, new Vector2(0f, 0f)),
    };

    // The counts are the source of truth for Pop(): they are counted while pushing, never hardcoded.
    private static int pushedColours;
    private static int pushedVars;

    /// <summary>
    /// Pushes the whole style. Call once, around WindowSystem.Draw(), and pair with <see cref="Pop"/>.
    /// Nothing is read from the current ImGui style; every value is a constant of this design.
    /// </summary>
    public static void Push()
    {
        pushedColours = 0;
        pushedVars = 0;

        foreach (var (slot, colour) in Colours)
        {
            ImGui.PushStyleColor(slot, colour);
            pushedColours++;
        }

        // The scale can change at runtime, so it is read on every push and never cached.
        var scale = ImGuiHelpers.GlobalScale;
        foreach (var (target, value) in UnscaledFloats)
        {
            ImGui.PushStyleVar(target, value);
            pushedVars++;
        }

        foreach (var (target, value) in Floats)
        {
            ImGui.PushStyleVar(target, value * scale);
            pushedVars++;
        }

        foreach (var (target, value) in Vectors)
        {
            ImGui.PushStyleVar(target, value * scale);
            pushedVars++;
        }

        foreach (var (target, value) in Alignments)
        {
            ImGui.PushStyleVar(target, value);
            pushedVars++;
        }
    }

    /// <summary>Pops exactly what <see cref="Push"/> pushed.</summary>
    public static void Pop()
    {
        if (pushedVars > 0)
        {
            ImGui.PopStyleVar(pushedVars);
        }

        if (pushedColours > 0)
        {
            ImGui.PopStyleColor(pushedColours);
        }

        pushedColours = 0;
        pushedVars = 0;
    }

    /// <summary>Current push counts, for log lines when something goes wrong.</summary>
    public static string Describe() => $"colours pushed: {pushedColours}, vars pushed: {pushedVars}";

    /// <summary>Names of ImGuiCol slots the table does not cover. Should be empty; log it once at startup.</summary>
    public static string[] UncoveredSlots()
    {
        var covered = Colours.Select(c => c.Slot).ToHashSet();
        return Enum.GetValues<ImGuiCol>()
            .Where(s => !covered.Contains(s) && !s.ToString().Equals("Count", StringComparison.OrdinalIgnoreCase))
            .Select(s => s.ToString())
            .ToArray();
    }

    // -------------------------------------------------------------------------
    // Lookups
    // -------------------------------------------------------------------------

    public static Vector4 StateColour(DoteState state) => state switch
    {
        DoteState.Mutual      => Mutual,
        DoteState.DotedThem   => IDoted,
        DoteState.TheyDotedMe => DotedMe,
        _                     => None,
    };

    public static Vector4 StateTint(DoteState state) => state switch
    {
        DoteState.Mutual      => MutualTint,
        DoteState.DotedThem   => IDotedTint,
        DoteState.TheyDotedMe => DotedMeTint,
        _                     => Cream,
    };

    // -------------------------------------------------------------------------
    // Decoration
    // -------------------------------------------------------------------------

    /// <summary>Cat ears peeking out from behind the window.</summary>
    public static void DrawEars(float scale)
    {
        var dl = ImGui.GetBackgroundDrawList();
        var pos = ImGui.GetWindowPos();
        var width = ImGui.GetWindowWidth();
        DrawEar(dl, pos + new Vector2(50 * scale, 0), -1, scale);
        DrawEar(dl, pos + new Vector2(width - (50 * scale), 0), 1, scale);
    }

    private static void DrawEar(ImDrawListPtr dl, Vector2 at, float side, float s)
    {
        Ear(at, 1f, Raspberry);
        Ear(at + new Vector2(0, 3.5f * s), 0.87f, Bubblegum);
        Ear(at + new Vector2(0, 8 * s), 0.55f, Sherbet);

        void Ear(Vector2 origin, float size, Vector4 colour)
        {
            var k = s * size;
            var inner = origin + new Vector2(-side * 25 * k, 8 * k);
            var outer = origin + new Vector2(side * 25 * k, 8 * k);
            var tip = origin + new Vector2(side * 9 * k, -25 * k);
            var steps = CurveSteps(50 * k);
            shape.Clear();
            shape.Add(inner);
            AddBezier(shape, inner, inner + new Vector2(side * 4 * k, -18 * k), tip + new Vector2(-side * 9 * k, -1 * k), tip, steps);
            AddBezier(shape, tip, tip + new Vector2(side * 9 * k, 1 * k), outer + new Vector2(side * 1 * k, -16 * k), outer, steps);
            FillConvex(dl, shape, colour);
        }
    }

    /// <summary>
    /// Gingham panel with a lace edge behind the two control rows.
    /// Draw it first; returns the Y position where the table may start.
    /// </summary>
    public static float DrawControlPanel(float scale)
    {
        var dl = ImGui.GetWindowDrawList();
        var pos = ImGui.GetWindowPos();
        var size = ImGui.GetWindowSize();
        var top = pos.Y + ImGui.GetFrameHeight();
        var rows = (ImGui.GetFrameHeight() * 2) + (12 * scale) + ImGui.GetStyle().ItemSpacing.Y;
        var bottom = ImGui.GetCursorScreenPos().Y + rows;
        var left = pos.X + (2 * scale);
        var right = pos.X + size.X - (2 * scale);

        dl.PushClipRect(new Vector2(left, top), new Vector2(right, bottom + (14 * scale)), false);

        // Lace: a scalloped hem, each scallop with a small eyelet.
        var count = Math.Max(8, (int)MathF.Round((right - left) / (18 * scale)));
        var pitch = (right - left) / count;
        for (var i = 0; i < count; i++)
        {
            var c = new Vector2(left + (pitch * (i + 0.5f)), bottom);
            dl.AddCircleFilled(c, pitch * 0.53f, U32(Raspberry), 24);
            dl.AddCircleFilled(c, (pitch * 0.53f) - (1.5f * scale), U32(Sherbet), 24);
            dl.AddCircleFilled(c + new Vector2(0, pitch * 0.24f), 1.7f * scale, U32(Raspberry), 10);
        }

        dl.AddRectFilled(new Vector2(left, top), new Vector2(right, bottom), U32(Sherbet));
        var check = 9 * scale;
        for (var y = top; y < bottom; y += check * 2)
            dl.AddRectFilled(new Vector2(left, y), new Vector2(right, MathF.Min(y + check, bottom)), U32(Gingham));
        for (var x = left; x < right; x += check * 2)
        {
            dl.AddRectFilled(new Vector2(x, top), new Vector2(x + check, bottom), U32(Gingham));
            for (var y = top; y < bottom; y += check * 2)
                dl.AddRectFilled(new Vector2(x, y), new Vector2(x + check, MathF.Min(y + check, bottom)), U32(GinghamCross));
        }

        dl.PopClipRect();
        return bottom + (pitch * 0.53f) + (7 * scale);
    }

    /// <summary>Sleepy heart shown when no row passes the current filters.</summary>
    public static void DrawEmptyState(Vector2 min, Vector2 max, float scale)
    {
        const string line = "Nobody to dote on yet";
        const string hint = "Try a wider scan range or more filters";
        var dl = ImGui.GetWindowDrawList();
        dl.PushClipRect(min, max, false);
        dl.AddRectFilled(min + new Vector2(scale, scale), max - new Vector2(scale, scale), U32(Cream));

        var tight = max.Y - min.Y < 130 * scale;
        var c = new Vector2((min.X + max.X) / 2, ((min.Y + max.Y) / 2) - (24 * scale));
        if (!tight)
        {
            var w = 82 * scale;
            Heart(dl, c, w + (6 * scale), Raspberry);
            Heart(dl, c, w, Bubblegum);
            var ink = U32(Plum);
            foreach (var side in new[] { -1f, 1f })
            {
                // Closed eyes and blush, as on the plugin icon.
                dl.PathArcTo(c + new Vector2(side * 15 * scale, -9 * scale), 5.5f * scale, 0.25f, MathF.PI - 0.25f, 10);
                dl.PathStroke(ink, ImDrawFlags.None, 2.2f * scale);
                dl.AddCircleFilled(c + new Vector2(side * 24 * scale, 1 * scale), 4.5f * scale, U32(HeartGrab), 16);
            }

            dl.AddCircle(c + new Vector2(0, 4 * scale), 3.2f * scale, ink, 16, 2 * scale);
            Heart(dl, c + new Vector2(50 * scale, -24 * scale), 15 * scale, Raspberry);
            Heart(dl, c + new Vector2(64 * scale, -40 * scale), 9 * scale, HeartGrab);
            Heart(dl, c + new Vector2(-54 * scale, -18 * scale), 10 * scale, HeartGrab);
        }

        var textTop = tight ? ((min.Y + max.Y) / 2) - ImGui.GetTextLineHeight() : c.Y + (47 * scale);
        CentredText(line, textTop, Plum);
        CentredText(hint, textTop + ImGui.GetTextLineHeight() + (1 * scale), Mauve);
        dl.PopClipRect();

        void CentredText(string text, float y, Vector4 colour)
            => dl.AddText(new Vector2(MathF.Round(c.X - (ImGui.CalcTextSize(text).X / 2)), MathF.Round(y)), U32(colour), text);
    }

    // -------------------------------------------------------------------------
    // Widgets
    // -------------------------------------------------------------------------

    /// <summary>Outlined button for everything except giving a dote.</summary>
    public static bool SoftButton(string label, float scale)
    {
        ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize, 1.5f * scale);
        var pressed = ImGui.Button(label);
        ImGui.PopStyleVar();
        return pressed;
    }

    /// <summary>Heart button. Filled while a dote is owed, outlined once you have doted.</summary>
    public static bool DoteButton(string id, bool alreadyDoted, float scale)
    {
        var height = ImGui.GetFrameHeight();
        var size = new Vector2(height + (10 * scale), height);
        var fill = alreadyDoted ? Milk : Raspberry;

        ImGui.PushStyleColor(ImGuiCol.Button, fill);
        ImGui.PushStyleColor(ImGuiCol.ButtonHovered, alreadyDoted ? Sherbet : RaspberryDeep);
        ImGui.PushStyleColor(ImGuiCol.ButtonActive, alreadyDoted ? GinghamCross : RaspberryDeep);
        ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize, 1.5f * scale);
        var pressed = ImGui.Button($"##dote{id}", size);
        ImGui.PopStyleVar();
        ImGui.PopStyleColor(3);

        var centre = (ImGui.GetItemRectMin() + ImGui.GetItemRectMax()) / 2;
        var heart = (ImGui.IsItemHovered() ? 18f : 15f) * scale;
        Heart(ImGui.GetWindowDrawList(), centre, heart, alreadyDoted ? Raspberry : OnRaspberry);
        return pressed;
    }

    /// <summary>A normal ImGui slider wearing a filled track and a heart for a grab.</summary>
    public static bool HeartSlider(string id, ref float value, float min, float max, string format, float width, float scale)
    {
        var dl = ImGui.GetWindowDrawList();
        var from = ImGui.GetCursorScreenPos();
        var height = ImGui.GetFrameHeight();
        var to = from + new Vector2(width, height);
        var rounding = height / 2;
        var grab = 24 * scale;
        var t = Math.Clamp((value - min) / (max - min), 0f, 1f);
        var x = from.X + (2 * scale) + (grab / 2) + (t * (width - grab - (4 * scale)));

        dl.AddRectFilled(from, to, U32(Milk), rounding);
        dl.AddRectFilled(from, new Vector2(MathF.Min(x + (grab / 2) + (2 * scale), to.X), to.Y), U32(GinghamCross), rounding);
        dl.AddRect(from, to, U32(Raspberry), rounding, ImDrawFlags.None, 1.5f * scale);
        Heart(dl, new Vector2(x, from.Y + (height / 2)), 22 * scale, Milk);
        Heart(dl, new Vector2(x, from.Y + (height / 2)), 17 * scale, HeartGrab);

        foreach (var slot in new[] { ImGuiCol.FrameBg, ImGuiCol.FrameBgHovered, ImGuiCol.FrameBgActive, ImGuiCol.SliderGrab, ImGuiCol.SliderGrabActive })
            ImGui.PushStyleColor(slot, Clear);
        ImGui.SetNextItemWidth(width);
        var changed = ImGui.SliderFloat(id, ref value, min, max, format);
        ImGui.PopStyleColor(5);
        return changed;
    }

    public enum Badge { FullHeart, ArrowOut, ArrowIn, HollowHeart, BrokenHeart }

    public static Badge StateBadge(DoteState state) => state switch
    {
        DoteState.Mutual      => Badge.FullHeart,
        DoteState.DotedThem   => Badge.ArrowOut,
        DoteState.TheyDotedMe => Badge.ArrowIn,
        _                     => Badge.HollowHeart,
    };

    public static float BadgeSize(float scale) => 18 * scale;

    public static float FilterWidth(string label, float scale)
        => BadgeSize(scale) + (4 * scale) + ImGui.CalcTextSize(label).X;

    /// <summary>Filter toggle. Filled badge means shown, hollow badge means hidden.</summary>
    public static bool FilterToggle(string label, Badge badge, Vector4 colour, ref bool on, float scale)
    {
        var from = ImGui.GetCursorScreenPos();
        var size = new Vector2(FilterWidth(label, scale), ImGui.GetFrameHeight());
        var pressed = ImGui.InvisibleButton($"##filter{label}", size);
        if (pressed)
            on = !on;

        var dl = ImGui.GetWindowDrawList();
        var hovered = ImGui.IsItemHovered();
        var badgeSize = BadgeSize(scale);
        DrawBadge(dl, from + new Vector2(badgeSize / 2, size.Y / 2), badge, colour, on, scale);
        var textPos = from + new Vector2(badgeSize + (4 * scale), (size.Y - ImGui.GetTextLineHeight()) / 2);
        dl.AddText(textPos, U32(on ? colour : Mauve), label);
        if (hovered || ImGui.IsItemFocused())
        {
            var y = textPos.Y + ImGui.GetTextLineHeight();
            dl.AddLine(new Vector2(textPos.X, y), new Vector2(from.X + size.X, y), U32(on ? colour : Mauve), 1.5f * scale);
        }

        if (hovered)
            ImGui.SetTooltip(on ? $"Showing: {label}" : $"Hidden: {label}");
        return pressed;
    }

    /// <summary>State badge as a layout item, for table rows.</summary>
    public static void BadgeItem(Badge badge, Vector4 colour, string tooltip, float scale)
    {
        var from = ImGui.GetCursorScreenPos();
        var size = new Vector2(BadgeSize(scale), ImGui.GetFrameHeight());
        ImGui.Dummy(size);
        DrawBadge(ImGui.GetWindowDrawList(), from + (size / 2), badge, colour, true, scale);
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip(tooltip);
    }

    /// <summary>Letter badge used when a game icon is not available.</summary>
    public static void LetterBadge(string letter, Vector4 colour, string tooltip, float scale)
    {
        var from = ImGui.GetCursorScreenPos();
        var size = new Vector2(20 * scale, ImGui.GetFrameHeight());
        ImGui.Dummy(size);
        var dl = ImGui.GetWindowDrawList();
        dl.AddCircleFilled(from + (size / 2), 9 * scale, U32(colour), 24);
        dl.AddText(from + ((size - ImGui.CalcTextSize(letter)) / 2), U32(OnRaspberry), letter);
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip(tooltip);
    }

    // -------------------------------------------------------------------------
    // Shapes
    // -------------------------------------------------------------------------

    private static void DrawBadge(ImDrawListPtr dl, Vector2 c, Badge badge, Vector4 colour, bool on, float s)
    {
        var radius = BadgeSize(s) / 2;
        var mark = OnRaspberry;
        dl.AddCircleFilled(c, radius, U32(on ? colour : Mauve), 28);
        if (!on)
        {
            // Empty ring, like an unticked checkbox. The label still names the filter.
            dl.AddCircleFilled(c, radius - (1.8f * s), U32(Cream), 28);
            return;
        }

        switch (badge)
        {
            case Badge.FullHeart:
                Heart(dl, c + new Vector2(0, 0.5f * s), 12 * s, mark);
                break;
            case Badge.HollowHeart:
                Heart(dl, c + new Vector2(0, 0.5f * s), 12.5f * s, mark);
                Heart(dl, c + new Vector2(0, 0.3f * s), 7.5f * s, colour);
                break;
            case Badge.BrokenHeart:
                Heart(dl, c + new Vector2(0, 0.5f * s), 13 * s, mark);
                dl.PathLineTo(c + new Vector2(0.5f, -5) * s);
                dl.PathLineTo(c + new Vector2(-1.8f, -1.3f) * s);
                dl.PathLineTo(c + new Vector2(1.8f, 0.8f) * s);
                dl.PathLineTo(c + new Vector2(-0.3f, 6.5f) * s);
                dl.PathStroke(U32(colour), ImDrawFlags.None, 1.7f * s);
                break;
            case Badge.ArrowOut:
            case Badge.ArrowIn:
                var d = (badge == Badge.ArrowOut ? 1 : -1) * s;
                var head = c + (new Vector2(3.4f, -3.4f) * d);
                dl.AddLine(c + (new Vector2(-3.6f, 3.6f) * d), head, U32(mark), 2.2f * s);
                dl.PathLineTo(head + (new Vector2(-6.2f, 0) * d));
                dl.PathLineTo(head);
                dl.PathLineTo(head + (new Vector2(0, 6.2f) * d));
                dl.PathStroke(U32(mark), ImDrawFlags.None, 2.2f * s);
                break;
        }
    }

    /// <summary>Filled heart, built from two convex halves so ImGui can fill it cleanly.</summary>
    public static void Heart(ImDrawListPtr dl, Vector2 centre, float width, Vector4 colour)
    {
        const float a = 0.23f, r = 0.27f, cy = -0.15f, tip = 0.46f, from = -2.5903f, to = 0.789f;
        var steps = CurveSteps(width * r * (to - from));
        foreach (var side in new[] { 1f, -1f })
        {
            // Both halves overlap the centre line slightly to hide the seam.
            var seam = -0.02f;
            shape.Clear();
            shape.Add(At(0, tip));
            shape.Add(At(seam, cy - 0.1414f));
            for (var i = 0; i <= steps; i++)
            {
                var angle = from + ((to - from) * i / steps);
                shape.Add(At(a + (r * MathF.Cos(angle)), cy + (r * MathF.Sin(angle))));
            }

            FillConvex(dl, shape, colour);

            Vector2 At(float x, float y) => centre + (new Vector2(x * side, y) * width);
        }
    }

    // Reused by every shape; ImGui drawing only happens on the UI thread.
    private static readonly List<Vector2> shape = new(80);

    /// <summary>Number of line segments for a curve of the given length in pixels: about one per 2px, within 14..64.</summary>
    private static int CurveSteps(float lengthPx) => Math.Clamp((int)MathF.Ceiling(lengthPx / 2f), 14, 64);

    /// <summary>Appends a cubic Bezier curve to <paramref name="into"/>, excluding its start point.</summary>
    private static void AddBezier(List<Vector2> into, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, int steps)
    {
        for (var i = 1; i <= steps; i++)
        {
            var t = (float)i / steps;
            var u = 1f - t;
            into.Add((u * u * u * p0) + (3 * u * u * t * p1) + (3 * u * t * t * p2) + (t * t * t * p3));
        }
    }

    /// <summary>
    /// Fills a convex polygon. ImGui's anti-aliasing fringe only works when the points run clockwise on screen;
    /// a counter-clockwise shape gets an "inward" fringe and a rough, jagged edge. Mirrored shapes (the left half
    /// of a heart, the left ear) come out counter-clockwise, so the order is fixed here, never at the call sites.
    /// </summary>
    private static void FillConvex(ImDrawListPtr dl, List<Vector2> points, Vector4 colour)
    {
        // Shoelace sum: positive means clockwise in screen coordinates (y down).
        var area = 0f;
        for (var i = 0; i < points.Count; i++)
        {
            var p = points[i];
            var q = points[(i + 1) % points.Count];
            area += (p.X * q.Y) - (q.X * p.Y);
        }

        if (area >= 0f)
        {
            for (var i = 0; i < points.Count; i++)
            {
                dl.PathLineTo(points[i]);
            }
        }
        else
        {
            for (var i = points.Count - 1; i >= 0; i--)
            {
                dl.PathLineTo(points[i]);
            }
        }

        dl.PathFillConvex(U32(colour));
    }

    private static Vector4 Clear => Vector4.Zero;

    private static uint U32(Vector4 colour) => ImGui.GetColorU32(colour);

    private static Vector4 Hex(string hex)
    {
        var v = uint.Parse(hex.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        return new Vector4(((v >> 16) & 255) / 255f, ((v >> 8) & 255) / 255f, (v & 255) / 255f, 1f);
    }
}
