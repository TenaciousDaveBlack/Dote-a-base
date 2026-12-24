using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;

namespace DoteTracker.Theme;

/// <summary>
/// The kawaii styles: window style (colours come from a <see cref="KawaiiPalette"/>) and hand-drawn widgets for Dote-a-base.
/// Pushed as one scope around the plugin's WindowSystem.Draw(); the user's Dalamud style is left alone.
/// </summary>
public static class KawaiiTheme
{
    // -------------------------------------------------------------------------
    // Palette (see KawaiiPalette): colour roles as read-through properties
    // -------------------------------------------------------------------------

    // The palette of the style being drawn this frame; set by Push(). Everything below reads from it.
    private static KawaiiPalette current = KawaiiPalette.StrawberryMilk;

    /// <summary>The palette of the style currently pushed (or, outside a frame, the last one pushed).</summary>
    public static KawaiiPalette Palette => current;

    public static Vector4 Milk           => current.Milk;
    public static Vector4 Cream          => current.Cream;
    public static Vector4 Sherbet        => current.Sherbet;
    public static Vector4 Gingham        => current.Gingham;
    public static Vector4 GinghamCross   => current.GinghamCross;
    public static Vector4 Bubblegum      => current.Bubblegum;
    public static Vector4 Plum           => current.Plum;
    public static Vector4 Mauve          => current.Mauve;
    public static Vector4 Raspberry      => current.Raspberry;
    public static Vector4 RaspberryDeep  => current.RaspberryDeep;
    public static Vector4 HeartGrab      => current.HeartGrab;
    public static Vector4 Lace           => current.Lace;
    public static Vector4 OnRaspberry    => current.OnRaspberry;
    public static Vector4 Mutual         => current.Mutual;
    public static Vector4 IDoted         => current.IDoted;
    public static Vector4 DotedMe        => current.DotedMe;
    public static Vector4 None           => current.None;
    public static Vector4 Missed         => current.Missed;
    public static Vector4 MutualTint     => current.MutualTint;
    public static Vector4 IDotedTint     => current.IDotedTint;
    public static Vector4 DotedMeTint    => current.DotedMeTint;
    public static Vector4 MissedTint     => current.MissedTint;
    public static Vector4 Party          => current.Party;
    public static Vector4 Friend         => current.Friend;
    // -------------------------------------------------------------------------

    // Every ImGuiCol slot is listed on purpose, including those the plugin does not use yet: a slot left out
    // would take the player's Dalamud theme the moment a widget using it is added.
    private static readonly Dictionary<KawaiiPalette, (ImGuiCol Slot, Vector4 Colour)[]> ColourTables = new();

    private static (ImGuiCol Slot, Vector4 Colour)[] ColoursOf(KawaiiPalette palette)
    {
        if (!ColourTables.TryGetValue(palette, out var table))
        {
            table = BuildColours(palette);
            ColourTables[palette] = table;
        }

        return table;
    }

    private static (ImGuiCol Slot, Vector4 Colour)[] BuildColours(KawaiiPalette p) => new (ImGuiCol, Vector4)[]
    {
        (ImGuiCol.Text, p.Plum),
        (ImGuiCol.TextDisabled, p.Mauve),
        (ImGuiCol.WindowBg, p.Milk),
        (ImGuiCol.ChildBg, p.Cream),
        (ImGuiCol.PopupBg, p.Cream),

        (ImGuiCol.Border, p.Raspberry),
        (ImGuiCol.BorderShadow, Clear),

        (ImGuiCol.FrameBg, p.Milk),
        (ImGuiCol.FrameBgHovered, p.Sherbet),
        (ImGuiCol.FrameBgActive, p.Sherbet),

        (ImGuiCol.TitleBg, p.Bubblegum),
        (ImGuiCol.TitleBgActive, p.Bubblegum),
        (ImGuiCol.TitleBgCollapsed, p.Bubblegum),
        (ImGuiCol.MenuBarBg, p.Milk),

        (ImGuiCol.ScrollbarBg, p.Sherbet),
        (ImGuiCol.ScrollbarGrab, p.Raspberry),
        (ImGuiCol.ScrollbarGrabHovered, p.RaspberryDeep),
        (ImGuiCol.ScrollbarGrabActive, p.RaspberryDeep),

        (ImGuiCol.CheckMark, p.Raspberry),
        (ImGuiCol.SliderGrab, p.HeartGrab),
        (ImGuiCol.SliderGrabActive, p.HeartGrab),

        (ImGuiCol.Button, p.Milk),
        (ImGuiCol.ButtonHovered, p.Sherbet),
        (ImGuiCol.ButtonActive, p.GinghamCross),

        (ImGuiCol.Header, p.GinghamCross),
        (ImGuiCol.HeaderHovered, p.Gingham),
        (ImGuiCol.HeaderActive, p.Bubblegum),

        (ImGuiCol.Separator, p.Lace),
        (ImGuiCol.SeparatorHovered, p.Raspberry),
        (ImGuiCol.SeparatorActive, p.RaspberryDeep),
        (ImGuiCol.ResizeGrip, p.HeartGrab),
        (ImGuiCol.ResizeGripHovered, p.Raspberry),
        (ImGuiCol.ResizeGripActive, p.RaspberryDeep),

        (ImGuiCol.Tab, p.Sherbet),
        (ImGuiCol.TabHovered, p.Gingham),
        (ImGuiCol.TabActive, p.GinghamCross),
        (ImGuiCol.TabUnfocused, p.Sherbet),
        (ImGuiCol.TabUnfocusedActive, p.Gingham),

        (ImGuiCol.PlotLines, p.Raspberry),
        (ImGuiCol.PlotLinesHovered, p.RaspberryDeep),
        (ImGuiCol.PlotHistogram, p.HeartGrab),
        (ImGuiCol.PlotHistogramHovered, p.Raspberry),

        (ImGuiCol.TableHeaderBg, p.GinghamCross),
        (ImGuiCol.TableBorderStrong, p.Lace),
        (ImGuiCol.TableBorderLight, p.Lace),
        (ImGuiCol.TableRowBg, p.Cream),
        (ImGuiCol.TableRowBgAlt, p.Cream),

        (ImGuiCol.TextSelectedBg, p.Gingham with { W = 0.6f }),
        (ImGuiCol.DockingPreview, p.Raspberry with { W = 0.7f }),
        (ImGuiCol.DockingEmptyBg, p.Milk),
        (ImGuiCol.DragDropTarget, p.Raspberry),
        (ImGuiCol.NavHighlight, p.Raspberry),
        (ImGuiCol.NavWindowingHighlight, p.Raspberry with { W = 0.7f }),
        (ImGuiCol.NavWindowingDimBg, p.Scrim with { W = 0.3f }),
        (ImGuiCol.ModalWindowDimBg, p.Scrim with { W = 0.4f }),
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
    /// Pushes the whole style in the colours of <paramref name="palette"/>. Call once, around WindowSystem.Draw(), and pair with <see cref="Pop"/>.
    /// Nothing is read from the current ImGui style; every value is a constant of this design.
    /// </summary>
    public static void Push(KawaiiPalette palette)
    {
        pushedColours = 0;
        pushedVars = 0;

        current = palette;
        foreach (var (slot, colour) in ColoursOf(palette))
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
        var covered = ColoursOf(KawaiiPalette.StrawberryMilk).Select(c => c.Slot).ToHashSet();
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

    /// <summary>
    /// Cat ears peeking out from behind the window. Styles with <see cref="KawaiiPalette.SantaHat"/> wear a
    /// Santa hat on the top-left corner instead of the left ear.
    /// </summary>
    public static void DrawEars(float scale)
    {
        var dl = ImGui.GetBackgroundDrawList();
        var pos = ImGui.GetWindowPos();
        var width = ImGui.GetWindowWidth();
        if (current.SantaHat)
        {
            DrawSantaHat(ImGui.GetWindowDrawList(), pos + new Vector2(38 * scale, 2 * scale), scale);
        }
        else
        {
            DrawEar(dl, pos + new Vector2(50 * scale, 0), -1, scale);
        }

        DrawEar(dl, pos + new Vector2(width - (50 * scale), 0), 1, scale);
    }

    /// <summary>
    /// A small Santa hat sitting on the window's top edge, leaning to the left, with its fur brim overlapping
    /// the title bar. <paramref name="at"/> is the centre of the brim. It is drawn with the window's own draw
    /// list (in front of the title bar, behind other windows) with the clip rectangle opened up, so the part
    /// above the window is not cut off.
    /// </summary>
    private static void DrawSantaHat(ImDrawListPtr dl, Vector2 at, float s)
    {
        // The hat is built upright around the brim centre (x right, y down, in pixels at scale 1), then turned
        // anticlockwise by about 10 degrees and moved to "at".
        const float tilt = -0.17f;
        var cos = MathF.Cos(tilt);
        var sin = MathF.Sin(tilt);
        Vector2 P(float x, float y) => at + (new Vector2((x * cos) - (y * sin), (x * sin) + (y * cos)) * s);

        var red = Raspberry;
        var edge = RaspberryDeep;
        var fur = Cream;
        var line = 1.6f * s;
        var steps = CurveSteps(50 * s);

        dl.PushClipRectFullScreen();

        // Body: a cone leaning to the left; its right side bulges outwards.
        var tip = P(-14, -36);
        shape.Clear();
        shape.Add(P(-23, 0));
        shape.Add(P(23, 0));
        AddBezier(shape, P(23, 0), P(24, -15), P(10, -31), tip, steps);
        FillAndOutline(dl, shape, red, edge, line);

        // Pom-pom on the tip.
        dl.AddCircleFilled(P(-16, -37), 6.5f * s, U32(fur), 28);
        dl.AddCircle(P(-16, -37), 6.5f * s, U32(edge), 28, line);

        // Fur brim on top of the cone's base: a capsule, 56 wide and 12 high.
        shape.Clear();
        const float halfWidth = 28f;
        const float radius = 6f;
        const int capSteps = 10;
        for (var i = 0; i <= capSteps; i++)
        {
            var a = (-MathF.PI / 2) + (MathF.PI * i / capSteps);
            shape.Add(P((halfWidth - radius) + (radius * MathF.Cos(a)), radius * MathF.Sin(a)));
        }

        for (var i = 0; i <= capSteps; i++)
        {
            var a = (MathF.PI / 2) + (MathF.PI * i / capSteps);
            shape.Add(P(-(halfWidth - radius) + (radius * MathF.Cos(a)), radius * MathF.Sin(a)));
        }

        FillAndOutline(dl, shape, fur, edge, line);

        dl.PopClipRect();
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
            DrawHeartFace(dl, c, scale);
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

    /// <summary>
    /// The big heart with a face, as on the plugin icon: outlined heart, eyes, blush and a small mouth.
    /// <paramref name="c"/> is the centre of the heart. Asleep (the default) the eyes are closed arcs; when
    /// <paramref name="awake"/> they are open, unless <paramref name="blinking"/>. <paramref name="alpha"/>
    /// fades the whole drawing.
    /// </summary>
    private static void DrawHeartFace(ImDrawListPtr dl, Vector2 c, float scale, bool awake = false, bool blinking = false, float alpha = 1f)
    {
        var w = 82 * scale;
        Heart(dl, c, w + (6 * scale), With(Raspberry, alpha));
        Heart(dl, c, w, With(Bubblegum, alpha));
        var ink = U32(With(Plum, alpha));
        var blush = U32(With(HeartGrab, alpha));
        var shine = U32(With(Milk, alpha));
        var eyesOpen = awake && !blinking;
        foreach (var side in new[] { -1f, 1f })
        {
            if (eyesOpen)
            {
                // Open eye with a small highlight; the highlight uses the window ground so it shows in light and dark styles.
                var eye = c + new Vector2(side * 15 * scale, -6 * scale);
                dl.AddCircleFilled(eye, 5.2f * scale, ink, 20);
                dl.AddCircleFilled(eye + new Vector2(-1.7f * scale, -1.9f * scale), 1.8f * scale, shine, 12);
            }
            else
            {
                // Closed eyes, as on the plugin icon.
                dl.PathArcTo(c + new Vector2(side * 15 * scale, -9 * scale), 5.5f * scale, 0.25f, MathF.PI - 0.25f, 10);
                dl.PathStroke(ink, ImDrawFlags.None, 2.2f * scale);
            }

            dl.AddCircleFilled(c + new Vector2(side * 24 * scale, 1 * scale), 4.5f * scale, blush, 16);
        }

        dl.AddCircle(c + new Vector2(0, 4 * scale), 3.2f * scale, ink, 16, 2 * scale);
    }

    /// <summary>
    /// Screen shown instead of the window content while the player is not in the game world yet: an awake,
    /// blinking heart, the message with three bouncing dots, and a hint. <paramref name="alpha"/> (0..1) fades
    /// it in. Fills <paramref name="min"/>..<paramref name="max"/> as a card, like the empty state fills the table.
    /// </summary>
    public static void DrawWaitingState(Vector2 min, Vector2 max, float scale, float alpha)
    {
        const string line = "Waiting for game world";
        const string hint = "Log in to a character to start doting";
        if (alpha <= 0f)
        {
            return;
        }

        var time = (float)ImGui.GetTime();
        var dl = ImGui.GetWindowDrawList();
        var rounding = 12 * scale;
        dl.AddRectFilled(min, max, U32(With(Cream, alpha)), rounding);
        dl.AddRect(min, max, U32(With(Raspberry, alpha)), rounding, ImDrawFlags.None, 1.5f * scale);
        dl.PushClipRect(min, max, true);

        var tight = max.Y - min.Y < 130 * scale;
        var c = new Vector2((min.X + max.X) / 2, ((min.Y + max.Y) / 2) - (24 * scale));
        if (!tight)
        {
            // Blinks for a fraction of a second every 4.5 seconds.
            DrawHeartFace(dl, c, scale, awake: true, blinking: time % 4.5f > 4.3f, alpha);
        }

        var lineHeight = ImGui.GetTextLineHeight();
        var textTop = tight ? ((min.Y + max.Y) / 2) - lineHeight : c.Y + (47 * scale);

        // The message and its three dots are centred together.
        var dotRadius = 2.2f * scale;
        var dotStep = 7 * scale;
        var gap = 5 * scale;
        var textWidth = ImGui.CalcTextSize(line).X;
        var dotsWidth = (dotStep * 2) + (dotRadius * 2);
        var left = c.X - ((textWidth + gap + dotsWidth) / 2);
        dl.AddText(new Vector2(MathF.Round(left), MathF.Round(textTop)), U32(With(Plum, alpha)), line);
        for (var i = 0; i < 3; i++)
        {
            // Each dot hops once per cycle, a little after the one before it.
            var hop = MathF.Max(0f, MathF.Sin((time * 3.2f) - (i * 0.55f))) * 4 * scale;
            var centre = new Vector2(left + textWidth + gap + dotRadius + (i * dotStep), textTop + (lineHeight * 0.78f) - hop);
            dl.AddCircleFilled(centre, dotRadius, U32(With(Raspberry, alpha)), 12);
        }

        var hintWidth = ImGui.CalcTextSize(hint).X;
        dl.AddText(new Vector2(MathF.Round(c.X - (hintWidth / 2)), MathF.Round(textTop + lineHeight + (1 * scale))), U32(With(Mauve, alpha)), hint);
        dl.PopClipRect();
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
        // Hover only: an item stays "focused" after a click until another area is clicked, which left the line stuck.
        if (hovered)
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

    /// <summary>Fills a convex polygon (see <see cref="FillConvex"/>) and draws its closed outline.</summary>
    private static void FillAndOutline(ImDrawListPtr dl, List<Vector2> points, Vector4 fill, Vector4 outline, float thickness)
    {
        FillConvex(dl, points, fill);
        foreach (var point in points)
        {
            dl.PathLineTo(point);
        }

        dl.PathStroke(U32(outline), ImDrawFlags.Closed, thickness);
    }

    private static Vector4 Clear => Vector4.Zero;

    private static uint U32(Vector4 colour) => ImGui.GetColorU32(colour);

    /// <summary>The colour with its alpha multiplied by <paramref name="alpha"/>.</summary>
    private static Vector4 With(Vector4 colour, float alpha) => colour with { W = colour.W * alpha };

    private static Vector4 Hex(string hex)
    {
        var v = uint.Parse(hex.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        return new Vector4(((v >> 16) & 255) / 255f, ((v >> 8) & 255) / 255f, (v & 255) / 255f, 1f);
    }
}
