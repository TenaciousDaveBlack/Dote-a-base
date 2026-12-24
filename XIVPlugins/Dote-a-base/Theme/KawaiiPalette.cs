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

    // Overlays

    /// <summary>Colour of the dimming veil behind modal popups and window switching (alpha is set by the theme). Dark in every style.</summary>
    public required Vector4 Scrim { get; init; }

    // Decoration

    /// <summary>Whether the main window wears a Santa hat on its top-left corner, in place of the left ear.</summary>
    public bool SantaHat { get; init; }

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
        // Overlays
        Scrim         = Hex("#4A1F35"),
    };

    /// <summary>
    /// "Blackberry Milk": the dark style. Same roles, plum and aubergine grounds with light ink. Accents are
    /// bright and symbols on them dark (OnRaspberry is dark here), so badges and buttons keep their contrast.
    /// Text and badge contrast was checked against WCAG AA (4.5:1) for every pairing the windows draw.
    /// </summary>
    public static readonly KawaiiPalette BlackberryMilk = new()
    {
        // Grounds
        Milk          = Hex("#2A1424"),
        Cream         = Hex("#351B2E"),
        Sherbet       = Hex("#4A2540"),
        Gingham       = Hex("#5A2D4D"),
        GinghamCross  = Hex("#6B3659"),
        Bubblegum     = Hex("#7A2552"),
        // Ink and edges
        Plum          = Hex("#FFE9F2"),
        Mauve         = Hex("#B792A8"),
        Raspberry     = Hex("#FF6FA6"),
        RaspberryDeep = Hex("#E4508D"),
        HeartGrab     = Hex("#FF9CC2"),
        Lace          = Hex("#7A3E63"),
        OnRaspberry   = Hex("#2A1424"),
        // Dote states: badge fill and name text
        Mutual        = Hex("#B794FF"),
        IDoted        = Hex("#5FE0A8"),
        DotedMe       = Hex("#FF7A9C"),
        None          = Hex("#CDB7C3"),
        Missed        = Hex("#D79BB4"),
        // Row tints, one per state
        MutualTint    = Hex("#35244F"),
        IDotedTint    = Hex("#1F3A33"),
        DotedMeTint   = Hex("#4A2037"),
        MissedTint    = Hex("#3B2733"),
        // Affiliation
        Party         = Hex("#6DC8FF"),
        Friend        = Hex("#FFA85C"),
        // Overlays
        Scrim         = Hex("#0E0610"),
    };

    /// <summary>
    /// "Hot Caramel Milk": the warm caramel-and-cocoa style, medium to dark. Latte and cream grounds, near-black cocoa ink, milk-chocolate
    /// borders and caramel accents; the symbols on the dark accents are cream. Contrast was checked against
    /// WCAG AA (4.5:1) for every text pairing the windows draw (and 3:1 or better for badge symbols).
    /// </summary>
    public static readonly KawaiiPalette HotCaramelMilk = new()
    {
        // Grounds
        Milk          = Hex("#D6B692"),
        Cream         = Hex("#E3CBA9"),
        Sherbet       = Hex("#C09A72"),
        Gingham       = Hex("#B58D63"),
        GinghamCross  = Hex("#A87F55"),
        Bubblegum     = Hex("#C98B48"),
        // Ink and edges
        Plum          = Hex("#24130C"),
        Mauve         = Hex("#4A3022"),
        Raspberry     = Hex("#5C3019"),
        RaspberryDeep = Hex("#3F1F0F"),
        HeartGrab     = Hex("#8F4210"),
        Lace          = Hex("#A98660"),
        OnRaspberry   = Hex("#FFF1DE"),
        // Dote states: badge fill and name text
        Mutual        = Hex("#4B2C94"),
        IDoted        = Hex("#0F4A30"),
        DotedMe       = Hex("#8E1630"),
        None          = Hex("#4F382C"),
        Missed        = Hex("#663440"),
        // Row tints, one per state
        MutualTint    = Hex("#DACCE6"),
        IDotedTint    = Hex("#C6DDC3"),
        DotedMeTint   = Hex("#E9C3BC"),
        MissedTint    = Hex("#DEC4B8"),
        // Affiliation
        Party         = Hex("#0B4F75"),
        Friend        = Hex("#7F3600"),
        // Overlays
        Scrim         = Hex("#1E0E06"),
    };

    /// <summary>
    /// "Santa's Mistletoe Milk": the Christmas style, snow-white with holly red, mistletoe green and gold, and a
    /// Santa hat in place of the left ear. Only offered between 24 and 26 December (see SeasonalStyle). Text and
    /// badge contrast was checked against WCAG AA (4.5:1) for every pairing the windows draw. The title bar is
    /// gold, not red or green, because the ink on it is dark pine green in every light style.
    /// </summary>
    public static readonly KawaiiPalette SantasMistletoeMilk = new()
    {
        SantaHat = true,
        // Grounds
        Milk          = Hex("#FBF7F2"),
        Cream         = Hex("#FFFDF9"),
        Sherbet       = Hex("#E3F1E6"),
        Gingham       = Hex("#C7E4CF"),
        GinghamCross  = Hex("#A8D3B5"),
        Bubblegum     = Hex("#E8BC4A"),
        // Ink and edges
        Plum          = Hex("#14392A"),
        Mauve         = Hex("#4A6556"),
        Raspberry     = Hex("#B3202F"),
        RaspberryDeep = Hex("#8C1523"),
        HeartGrab     = Hex("#C4820A"),
        Lace          = Hex("#E5C97A"),
        OnRaspberry   = Hex("#FFFFFF"),
        // Dote states: badge fill and name text
        Mutual        = Hex("#1B6B3F"),
        IDoted        = Hex("#7D5600"),
        DotedMe       = Hex("#B3202F"),
        None          = Hex("#5A5048"),
        Missed        = Hex("#8A4F55"),
        // Row tints, one per state
        MutualTint    = Hex("#DCEFE1"),
        IDotedTint    = Hex("#F6EBC8"),
        DotedMeTint   = Hex("#F9DADC"),
        MissedTint    = Hex("#EFE3E1"),
        // Affiliation
        Party         = Hex("#0B5C8A"),
        Friend        = Hex("#7C3A91"),
        // Overlays
        Scrim         = Hex("#14281E"),
    };

    private static Vector4 Hex(string hex)
    {
        var v = uint.Parse(hex.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        return new Vector4(((v >> 16) & 255) / 255f, ((v >> 8) & 255) / 255f, (v & 255) / 255f, 1f);
    }
}
