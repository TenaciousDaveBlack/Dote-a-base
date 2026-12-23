using System;
using System.Globalization;
using System.Numerics;

namespace DoteTracker.Theme;

/// <summary>
/// The colours of one kawaii style, by role. <see cref="KawaiiTheme"/> draws and styles everything from the
/// palette it is given, so a new style is a new palette and nothing else. Role names describe use, not hue:
/// a dark palette keeps "Milk" for the window ground even though it is not milky there.
/// Compared by reference, never by value (the theme caches one style table per instance).
/// </summary>
public sealed class KawaiiPalette
{
    // Grounds

    /// <summary>Window background, buttons, slider track, legend strip.</summary>
    public required Vector4 Milk { get; init; }

    /// <summary>Table background and rows with no dotes yet.</summary>
    public required Vector4 Cream { get; init; }

    /// <summary>Control panel base, under the gingham.</summary>
    public required Vector4 Sherbet { get; init; }

    /// <summary>Gingham stripes on the control panel.</summary>
    public required Vector4 Gingham { get; init; }

    /// <summary>Where gingham stripes cross. Also the table header and slider fill.</summary>
    public required Vector4 GinghamCross { get; init; }

    /// <summary>Title bar and window ears.</summary>
    public required Vector4 Bubblegum { get; init; }

    // Ink and edges

    /// <summary>All neutral text, on every ground.</summary>
    public required Vector4 Plum { get; init; }

    /// <summary>Text and edges of switched-off filters, helper text.</summary>
    public required Vector4 Mauve { get; init; }

    /// <summary>Window frame, control borders, focus ring, primary dote button.</summary>
    public required Vector4 Raspberry { get; init; }

    /// <summary>Hovered or pressed primary button, and the lip under it.</summary>
    public required Vector4 RaspberryDeep { get; init; }

    /// <summary>Heart on the slider, outlined in milk so the value text stays readable over it.</summary>
    public required Vector4 HeartGrab { get; init; }

    /// <summary>Decorative table lines and lace dots only. Never a control edge.</summary>
    public required Vector4 Lace { get; init; }

    /// <summary>Hearts and symbols on raspberry and state badges.</summary>
    public required Vector4 OnRaspberry { get; init; }

    // Dote states: badge fill and name text

    /// <summary>Mutual: grape. Badge symbol: full heart.</summary>
    public required Vector4 Mutual { get; init; }

    /// <summary>I doted: melon-rind green. Badge symbol: arrow going out.</summary>
    public required Vector4 IDoted { get; init; }

    /// <summary>Doted me: strawberry. Badge symbol: arrow coming in.</summary>
    public required Vector4 DotedMe { get; init; }

    /// <summary>None: cocoa. Badge symbol: hollow heart.</summary>
    public required Vector4 None { get; init; }

    /// <summary>Missed: dusty rose. Badge symbol: broken heart.</summary>
    public required Vector4 Missed { get; init; }

    // Row tints, one per state

    /// <summary>Row tint for mutual dotes.</summary>
    public required Vector4 MutualTint { get; init; }

    /// <summary>Row tint for people I doted.</summary>
    public required Vector4 IDotedTint { get; init; }

    /// <summary>Row tint for people still waiting for a dote back.</summary>
    public required Vector4 DotedMeTint { get; init; }

    /// <summary>Row tint for people who doted me and left.</summary>
    public required Vector4 MissedTint { get; init; }

    // Affiliation

    /// <summary>Party member name and badge, while they have no dote state.</summary>
    public required Vector4 Party { get; init; }

    /// <summary>Friend name and badge, while they have no dote state.</summary>
    public required Vector4 Friend { get; init; }

    // -------------------------------------------------------------------------

    // Window style

    // -------------------------------------------------------------------------
    // Palettes
    // -------------------------------------------------------------------------

    /// <summary>"Strawberry Milk": the light style.</summary>
    public static readonly KawaiiPalette StrawberryMilk = new()
    {
        // Grounds
        Milk          = Hex("#FFF5F9"),
        Cream         = Hex("#FFFBFD"),
        Sherbet       = Hex("#FFD9E8"),
        Gingham       = Hex("#FFC6DC"),
        GinghamCross  = Hex("#FFB3D0"),
        Bubblegum     = Hex("#FF8FBC"),
        // Ink and edges
        Plum          = Hex("#4A1F35"),
        Mauve         = Hex("#7D4A62"),
        Raspberry     = Hex("#D11F68"),
        RaspberryDeep = Hex("#A81450"),
        HeartGrab     = Hex("#FF6FA6"),
        Lace          = Hex("#F5B5CE"),
        OnRaspberry   = Hex("#FFFFFF"),
        // Dote states: badge fill and name text
        Mutual        = Hex("#6A35C9"),
        IDoted        = Hex("#0A6E4E"),
        DotedMe       = Hex("#C4124F"),
        None          = Hex("#5E4552"),
        Missed        = Hex("#85506A"),
        // Row tints, one per state
        MutualTint    = Hex("#EBDFFF"),
        IDotedTint    = Hex("#D9F6E8"),
        DotedMeTint   = Hex("#FFDDE7"),
        MissedTint    = Hex("#F4E8EE"),
        // Affiliation
        Party         = Hex("#00618F"),
        Friend        = Hex("#9A4300"),
        // -------------------------------------------------------------------------
        // Window style
    };

    private static Vector4 Hex(string hex)
    {
        var v = uint.Parse(hex.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        return new Vector4(((v >> 16) & 255) / 255f, ((v >> 8) & 255) / 255f, (v & 255) / 255f, 1f);
    }
}
