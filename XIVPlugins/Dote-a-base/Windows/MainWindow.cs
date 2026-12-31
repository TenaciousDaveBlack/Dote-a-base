using Dalamud.Bindings.ImGui;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Interface;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Windowing;
using DoteTracker.Theme;
using DoteTracker.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace DoteTracker.Windows;

public sealed class MainWindow : Window
{
    private readonly Plugin plugin;

    private const int ICON_PARTYMEMBER = 61522; // GameIcon "Party Member"
    private const int ICON_FRIEND = 61551; // GameIcon "Friend"

    // Colour palette for DoteState indicators, used by the "Default" (Dalamud) style only.
    // Strawberry Milk has its own palette in KawaiiTheme.
    private static readonly Vector4 ColMutual      = new(0.30f, 0.50f, 0.90f, 1.0f); // Blue
    private static readonly Vector4 ColDotedThem   = new(0.20f, 0.90f, 0.20f, 1.0f); // Green
    private static readonly Vector4 ColTheyDotedMe = new(1.00f, 0.35f, 0.35f, 1.0f); // Red
    private static readonly Vector4 ColMissed      = new(1.00f, 0.35f, 0.35f, 0.6f); // Red, faded
    private static readonly Vector4 ColNone        = new(1.00f, 1.00f, 1.00f, 1.0f); // White
    private static readonly Vector4 ColPartyMember = new(0.0f, 0.7f, 1.0f, 1.0f); // Blue
    private static readonly Vector4 ColFriend      = new(1.0f, 0.5f, 0.0f, 1.0f); // Orange

    private IDisposable? pushedFont;

    private static float Scale => ImGuiHelpers.GlobalScale;

    /// <summary>True while the Strawberry Milk style scope is pushed for this frame (see <see cref="Plugin.StyleActive"/>).</summary>
    private bool Styled => plugin.StyleActive;

    public MainWindow(Plugin plugin)
        : base("Dote-a-base ##DoteTrackerMain",
               ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse)
    {
        this.plugin = plugin;
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(425, 260),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
        };

        TitleBarButtons.Add(new TitleBarButton
        {
            Icon = FontAwesomeIcon.Cog,
            Click = _ => plugin.ToggleConfigUI(),
            ShowTooltip = () => ImGui.SetTooltip("Open Settings"),
        });
    }

    public void Dispose() { }

    // Only the font is handled here (the title bar is measured with it); colours and metrics come from the
    // single style scope around WindowSystem.Draw().
    public override void PreDraw()
    {
        pushedFont = Styled ? plugin.Font?.Push() : null;
    }

    public override void PostDraw()
    {
        pushedFont?.Dispose();
        pushedFont = null;
    }

    // Loading screens and teleports also have no local player, for a moment. During that moment the window
    // shows its normal layout with an empty list ("Nobody to dote on yet"). Only when the player has been
    // missing for this long does the waiting screen fade in over it, so short loads do not make it flash.
    private const double WaitingDelaySeconds = 0.5;
    private const double WaitingFadeSeconds = 0.3;

    private double? waitingSince;
    private double lastWaitingFrame;

    /// <summary>How far the waiting screen has faded in (0 to 1); starts the timer on the first frame without a player.</summary>
    private float WaitingAlpha()
    {
        var now = ImGui.GetTime();
        // A gap in frames (window closed or collapsed meanwhile) means the old start time is stale.
        if (waitingSince == null || now - lastWaitingFrame > WaitingDelaySeconds)
        {
            waitingSince = now;
        }

        lastWaitingFrame = now;
        return (float)Math.Clamp((now - waitingSince.Value - WaitingDelaySeconds) / WaitingFadeSeconds, 0.0, 1.0);
    }

    public override void Draw()
    {
        var localPlayer = Plugin.ObjectTable.LocalPlayer;
        var waitingAlpha = 0f;
        if (localPlayer == null)
        {
            if (!Styled)
            {
                ImGui.TextUnformatted("Waiting for game world…");
                return;
            }

            waitingAlpha = WaitingAlpha();
        }
        else
        {
            waitingSince = null;
        }

        // Where the waiting screen goes, taken before anything else moves the cursor.
        var cardMin = ImGui.GetCursorScreenPos();
        var cardMax = cardMin + ImGui.GetContentRegionAvail();

        if (waitingAlpha >= 1f)
        {
            // Fully faded in: it replaces the layout. The ears belong to the window, so they stay.
            KawaiiTheme.DrawEars(Scale);
            KawaiiTheme.DrawWaitingState(cardMin, cardMax, Scale, 1f);
            return;
        }

        var tableTop = 0f;
        if (Styled)
        {
            KawaiiTheme.DrawEars(Scale);
            tableTop = KawaiiTheme.DrawControlPanel(Scale);
        }

        DrawTopBar();

        // Built once per frame, so the table and "Dote all" always agree on who is listed. It takes everybody
        // nearby out of the roster copy; what is left over is the "Missed" rows.
        var doteRoster = plugin.DoteState.GetRosterSnapshot();
        var listed = GetListedPlayers(localPlayer, doteRoster);

        DrawFilterRow(listed);

        if (Styled)
        {
            ImGui.SetCursorScreenPos(new Vector2(ImGui.GetCursorScreenPos().X, tableTop));
        }
        else
        {
            ImGui.Separator();
        }

        DrawNearbyTable(listed, doteRoster, localPlayer != null);
        //DrawRosterSection();

        if (waitingAlpha > 0f)
        {
            // Fading in: drawn over the layout, which it hides completely at full strength.
            KawaiiTheme.DrawWaitingState(cardMin, cardMax, Scale, waitingAlpha);
        }
    }

    // -------------------------------------------------------------------------
    // Sub-sections
    // -------------------------------------------------------------------------

    private void DrawTopBar()
    {
        var dist = plugin.Configuration.ScanDistance;
        var changed = false;

        if (Styled)
        {
            const string rangeLabel = "Scan Range";

            if (KawaiiTheme.SoftButton("Reset List", Scale))
                plugin.DoteState.Clear();

            ImGui.SameLine();
            var width = ImGui.GetContentRegionAvail().X - ImGui.CalcTextSize(rangeLabel).X - ImGui.GetStyle().ItemSpacing.X;
            changed = KawaiiTheme.HeartSlider("##ScanRange", ref dist, 5.0f, 100.0f, "%.0f yalms", width, Scale);

            ImGui.SameLine();
            ImGui.AlignTextToFramePadding();
            ImGui.TextUnformatted(rangeLabel);
        }
        else
        {
            if (ImGui.Button("Reset List"))
                plugin.DoteState.Clear();

            ImGui.SameLine();
            ImGui.SetNextItemWidth(260 * Scale);
            changed = ImGui.SliderFloat("Scan Range", ref dist, 5.0f, 100.0f, "%.0f yalms");
        }

        if (changed)
        {
            plugin.Configuration.ScanDistance = dist;
            plugin.Configuration.Save();
        }
    }

    /// <summary>
    /// The row under the top bar: the filters, "Dote all" while Control is held, or the stop button during a run.
    /// </summary>
    private void DrawFilterRow(IReadOnlyList<ListedPlayer> listed)
    {
        var runner = plugin.DoteAll;
        if (runner.IsRunning)
        {
            var left = runner.Remaining > 0 ? $"{runner.Remaining} left" : "finishing";
            var label = runner.IsStopping ? "Stopping..." : $"Stop doting all ({left})";
            if (RowButton($"{label}###DoteAllStop", runner.IsStopping))
            {
                runner.Stop();
            }
        }
        else if (ImGui.GetIO().KeyCtrl)
        {
            if (RowButton("Dote all###DoteAllStart", listed.Count == 0, "Dotes all currently listed players nearby"))
            {
                runner.Start(listed.Select(l => l.Player.GameObjectId));
            }
        }
        else
        {
            DrawLegend();
        }
    }

    /// <summary>A full-width button taking exactly the room of the filter row, so the table does not move.</summary>
    private bool RowButton(string label, bool disabled, string? tooltip = null)
    {
        var width = ImGui.GetContentRegionAvail().X;
        var height = ImGui.GetFrameHeight();

        if (Styled)
        {
            height += 4 * Scale;
            ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize, 1.5f * Scale);
        }
        else
        {
            ImGui.Spacing();
        }

        ImGui.BeginDisabled(disabled);
        var pressed = ImGui.Button(label, new Vector2(width, height));
        ImGui.EndDisabled();

        // Asked right after the button, before any spacing becomes the last item. Also shown while greyed out.
        if (tooltip != null && ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
        {
            ImGui.SetTooltip(tooltip);
        }

        if (Styled)
        {
            ImGui.PopStyleVar();
        }
        else
        {
            ImGui.Spacing();
        }

        return pressed;
    }

    private void DrawLegend()
    {
        if (Styled)
        {
            DrawLegendStyled();
        }
        else
        {
            DrawLegendDefault();
        }
    }

    private void DrawLegendStyled()
    {
        var config = plugin.Configuration;
        var filters = new (string Label, KawaiiTheme.Badge Badge, Vector4 Colour, bool On, Action<bool> Set)[]
        {
            ("Mutual",   KawaiiTheme.Badge.FullHeart,   KawaiiTheme.Mutual,  config.ShowMutual,    v => config.ShowMutual = v),
            ("I Doted",  KawaiiTheme.Badge.ArrowOut,    KawaiiTheme.IDoted,  config.ShowDotedThem, v => config.ShowDotedThem = v),
            ("Doted me", KawaiiTheme.Badge.ArrowIn,     KawaiiTheme.DotedMe, config.ShowDotedMe,   v => config.ShowDotedMe = v),
            ("None",     KawaiiTheme.Badge.HollowHeart, KawaiiTheme.None,    config.ShowNone,      v => config.ShowNone = v),
            ("Missed",   KawaiiTheme.Badge.BrokenHeart, KawaiiTheme.Missed,  config.ShowMissed,    v => config.ShowMissed = v),
        };

        // A plain strip keeps the coloured labels off the gingham, where they would lose contrast.
        var from = ImGui.GetCursorScreenPos();
        var strip = new Vector2(ImGui.GetContentRegionAvail().X, ImGui.GetFrameHeight() + (4 * Scale));
        var dl = ImGui.GetWindowDrawList();
        dl.AddRectFilled(from, from + strip, ImGui.GetColorU32(KawaiiTheme.Milk), strip.Y / 2);
        dl.AddRect(from, from + strip, ImGui.GetColorU32(KawaiiTheme.Raspberry), strip.Y / 2, ImDrawFlags.None, 1.5f * Scale);

        var inset = 7 * Scale;
        var used = filters.Sum(f => KawaiiTheme.FilterWidth(f.Label, Scale));
        var gap = MathF.Min(28 * Scale, (strip.X - (inset * 2) - used) / (filters.Length - 1));
        var x = from.X + inset;
        foreach (var filter in filters)
        {
            ImGui.SetCursorScreenPos(new Vector2(MathF.Round(x), from.Y + (2 * Scale)));
            var on = filter.On;
            if (KawaiiTheme.FilterToggle(filter.Label, filter.Badge, filter.Colour, ref on, Scale))
            {
                filter.Set(on);
                config.Save();
            }

            x += KawaiiTheme.FilterWidth(filter.Label, Scale) + gap;
        }
    }

    private void DrawLegendDefault()
    {
        var showMutual = plugin.Configuration.ShowMutual;
        var showDotedThem = plugin.Configuration.ShowDotedThem;
        var showDotedMe = plugin.Configuration.ShowDotedMe;
        var showNone = plugin.Configuration.ShowNone;
        var showMissed = plugin.Configuration.ShowMissed;

        ImGui.Spacing();
        ImGui.PushStyleColor(ImGuiCol.Text, ColMutual);
        if (ImGui.Checkbox($"Mutual", ref showMutual))
        {
            plugin.Configuration.ShowMutual = showMutual;
            plugin.Configuration.Save();
        }
        ImGui.PopStyleColor();
        ImGui.SameLine();
        ImGui.PushStyleColor(ImGuiCol.Text, ColDotedThem);
        if (ImGui.Checkbox($"I Doted", ref showDotedThem))
        {
            plugin.Configuration.ShowDotedThem = showDotedThem;
            plugin.Configuration.Save();
        }
        ImGui.PopStyleColor();
        ImGui.SameLine();
        ImGui.PushStyleColor(ImGuiCol.Text, ColTheyDotedMe);
        if (ImGui.Checkbox($"Doted me", ref showDotedMe))
        {
            plugin.Configuration.ShowDotedMe = showDotedMe;
            plugin.Configuration.Save();
        }
        ImGui.PopStyleColor();
        ImGui.SameLine();
        ImGui.PushStyleColor(ImGuiCol.Text, ColNone);
        if (ImGui.Checkbox($"None", ref showNone))
        {
            plugin.Configuration.ShowNone = showNone;
            plugin.Configuration.Save();
        }
        ImGui.PopStyleColor();
        ImGui.SameLine();
        ImGui.PushStyleColor(ImGuiCol.Text, ColMissed);
        if (ImGui.Checkbox($"Missed", ref showMissed))
        {
            plugin.Configuration.ShowMissed = showMissed;
            plugin.Configuration.Save();
        }
        ImGui.PopStyleColor();
        ImGui.Spacing();
    }

    private readonly record struct ListedPlayer(IPlayerCharacter Player, string NormalizedName, DoteState State);

    /// <summary>
    /// The characters the table shows, in its order: within scan range, not ignored and passing the filters.
    /// Every name in range is removed from <paramref name="doteRoster"/>, shown or not.
    /// </summary>
    private List<ListedPlayer> GetListedPlayers(IPlayerCharacter? localPlayer, IDictionary<string, DoteState> doteRoster)
    {
        var listed = new List<ListedPlayer>();
        if (localPlayer == null)
        {
            return listed; // no player yet: nothing can be nearby
        }

        var nearbyPlayers = PlayerManager.GetNearbyPlayers();
        var nearbyPlayersSorted = plugin.Configuration.SortByAffiliation
            ? nearbyPlayers.OrderBy(p =>
                {
                    int arbitrarySorter = 9;
                    if (PlayerManager.IsPartyMember(p)) arbitrarySorter = 0;
                    else if (PlayerManager.IsFriend(p)) arbitrarySorter = 1;
                    return $"{arbitrarySorter}-{p.Name.TextValue}";
                }) // Sort players by Party, Friend, and Name
            : nearbyPlayers.OrderBy(p => p.Name.TextValue); // Sort players by name

        foreach (var player in nearbyPlayersSorted)
        {
            var distance = Vector3.Distance(localPlayer.Position, player.Position);
            if (distance >= plugin.Configuration.ScanDistance) continue;

            var normalizedName = DoteTrackerState.NormalizeName(player.Name.TextValue);
            if (doteRoster.TryGetValue(normalizedName, out var state))
            {
                doteRoster.Remove(normalizedName);
            }

            if (plugin.DoteState.IsIgnored(normalizedName))
            {
                continue;
            }

            if ((state == DoteState.None && !plugin.Configuration.ShowNone) ||
                (state == DoteState.Mutual && !plugin.Configuration.ShowMutual) ||
                (state == DoteState.DotedThem && !plugin.Configuration.ShowDotedThem) ||
                (state == DoteState.TheyDotedMe && !plugin.Configuration.ShowDotedMe))
            {
                continue;
            }

            listed.Add(new ListedPlayer(player, normalizedName, state));
        }

        return listed;
    }

    private void DrawNearbyTable(IReadOnlyList<ListedPlayer> listed, IDictionary<string, DoteState> doteRoster,
        bool hasPlayer)
    {
        var styled = Styled;
        var tableHeight = ImGui.GetContentRegionAvail().Y;
        var tableMin = ImGui.GetCursorScreenPos();
        var tableMax = tableMin + ImGui.GetContentRegionAvail();
        var rowsDrawn = 0;
        var ctrlHeld = ImGui.GetIO().KeyCtrl;

        if (!ImGui.BeginTable("##NearbyPlayers", 3,
                ImGuiTableFlags.Borders             |
                ImGuiTableFlags.RowBg               |
                ImGuiTableFlags.ScrollY             |
                ImGuiTableFlags.SizingStretchProp,
                new Vector2(0, tableHeight)))
            return;

        ImGui.TableSetupScrollFreeze(0, 1);
        ImGui.TableSetupColumn(" ", ImGuiTableColumnFlags.WidthFixed, 20 * Scale);
        ImGui.TableSetupColumn("Player Name", ImGuiTableColumnFlags.WidthStretch | ImGuiTableColumnFlags.NoHide);
        ImGui.TableSetupColumn(" ", ImGuiTableColumnFlags.WidthFixed, (styled ? 106 : 100) * Scale);

        ImGui.TableNextRow(ImGuiTableRowFlags.Headers);
        if (ImGui.TableNextColumn())
        {
            ImGui.TableHeader(" ");
            if (ImGui.IsItemHovered())
            {
                ImGui.BeginTooltip();
                ImGui.TextUnformatted("Sort by party, friend, name");
                ImGui.EndTooltip();
            }
            if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
            {
                plugin.Configuration.SortByAffiliation = true;
                plugin.Configuration.Save();
            }
        }

        if (ImGui.TableNextColumn())
        {
            ImGui.TableHeader("Player Name");
            if (ImGui.IsItemHovered())
            {
                ImGui.BeginTooltip();
                ImGui.TextUnformatted("Sort by name");
                ImGui.EndTooltip();
            }
            if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
            {
                plugin.Configuration.SortByAffiliation = false;
                plugin.Configuration.Save();
            }
        }

        if (ImGui.TableNextColumn())
        {
            ImGui.TableHeader(" ");
        }


        var iconPartyMemberTexture = PluginServices.TextureProvider.GetFromGameIcon(new GameIconLookup(ICON_PARTYMEMBER));
        if (false == iconPartyMemberTexture.TryGetWrap(out var iconPartyMember, out _))
        {
            iconPartyMember = null;
        }

        var iconFriendTexture = PluginServices.TextureProvider.GetFromGameIcon(new GameIconLookup(ICON_FRIEND));
        if (false == iconFriendTexture.TryGetWrap(out var iconFriend, out _))
        {
            iconFriend = null;
        }

        foreach (var (player, normalizedName, state) in listed)
        {
            ImGui.TableNextRow();
            if (styled)
            {
                ImGui.TableSetBgColor(ImGuiTableBgTarget.RowBg0, ImGui.GetColorU32(KawaiiTheme.StateTint(state)));
            }

            rowsDrawn++;

            ImGui.TableSetColumnIndex(0);

            bool isPartyMember = false;
            bool isFriend = false;

            if (PlayerManager.IsPartyMember(player))
            {
                isPartyMember = true;
                if (iconPartyMember != null)
                {
                    ImGui.Image(iconPartyMember.Handle, new Vector2(20, 20) * Scale);
                    if (ImGui.IsItemHovered())
                    {
                        ImGui.BeginTooltip();
                        ImGui.TextUnformatted("Player is in your party");
                        ImGui.EndTooltip();
                    }
                }
                else if (styled)
                {
                    KawaiiTheme.LetterBadge("P", KawaiiTheme.Party, "Player is in your party", Scale);
                }
                else
                {
                    ImGui.AlignTextToFramePadding();
                    ImGui.TextUnformatted("P");
                }
            }
            else if (PlayerManager.IsFriend(player))
            {
                isFriend = true;
                if (iconFriend != null)
                {
                    ImGui.Image(iconFriend.Handle, new Vector2(20, 20) * Scale);
                    if (ImGui.IsItemHovered())
                    {
                        ImGui.BeginTooltip();
                        ImGui.TextUnformatted("Player is on your friendlist");
                        ImGui.EndTooltip();
                    }
                }
                else if (styled)
                {
                    KawaiiTheme.LetterBadge("F", KawaiiTheme.Friend, "Player is on your friendlist", Scale);
                }
                else
                {
                    ImGui.AlignTextToFramePadding();
                    ImGui.TextUnformatted("F");
                }
            }
            else
            {
                ImGui.AlignTextToFramePadding();
                ImGui.TextUnformatted(" ");
            }

            // Name (coloured by state)
            ImGui.TableSetColumnIndex(1);
            Vector4 nameColor;
            if (styled)
            {
                nameColor = state == DoteState.None
                    ? (isPartyMember ? KawaiiTheme.Party : isFriend ? KawaiiTheme.Friend : KawaiiTheme.None)
                    : KawaiiTheme.StateColour(state);
                KawaiiTheme.BadgeItem(KawaiiTheme.StateBadge(state), KawaiiTheme.StateColour(state), StateLabel(state), Scale);
                ImGui.SameLine();
            }
            else
            {
                nameColor = state == DoteState.None
                    ? (isPartyMember ? ColPartyMember : isFriend ? ColFriend : ColNone)
                    : StateColor(state);
            }

            ImGui.PushStyleColor(ImGuiCol.Text, nameColor);
            ImGui.AlignTextToFramePadding();
            ImGui.TextUnformatted(player.Name.TextValue);
            ImGui.PopStyleColor();

            // Target button — unique ID via GameObjectId
            ImGui.TableSetColumnIndex(2);
            if (ctrlHeld)
            {
                if (RemoveButton($"{player.GameObjectId}", styled) && ImGui.GetIO().KeyCtrl)
                {
                    plugin.DoteState.Ignore(normalizedName);
                }

                continue;
            }

            var targetClicked = styled
                ? KawaiiTheme.SoftButton($"Target##{player.GameObjectId}", Scale)
                : ImGui.Button($" Target ##{player.GameObjectId}");
            if (targetClicked)
                Plugin.TargetManager.Target = player;

            ImGui.SameLine();
            var doteClicked = styled
                ? KawaiiTheme.DoteButton($"{player.GameObjectId}", state is DoteState.DotedThem or DoteState.Mutual, Scale)
                : ImGui.Button($" ♥ ##{player.GameObjectId}");
            if (doteClicked)
            {
                if (Plugin.TargetManager.Target != player)
                    Plugin.TargetManager.Target = player;
                EmoteUtils.SendDote(146);
            }
        }

        // No missed rows without a player: during a load the list shows its empty state.
        if (hasPlayer && plugin.Configuration.ShowMissed)
        {
            foreach (var remaining in doteRoster)
            {
                var state = remaining.Value;
                if ((state != DoteState.TheyDotedMe || !plugin.Configuration.ShowDotedMe))
                {
                    continue;
                }

                if (plugin.DoteState.IsIgnored(remaining.Key))
                {
                    continue;
                }

                ImGui.TableNextRow();
                if (styled)
                {
                    ImGui.TableSetBgColor(ImGuiTableBgTarget.RowBg0, ImGui.GetColorU32(KawaiiTheme.MissedTint));
                }

                rowsDrawn++;
                ImGui.TableSetColumnIndex(0);
                ImGui.AlignTextToFramePadding();
                ImGui.TextUnformatted(" ");

                // Name (coloured by state)
                ImGui.TableSetColumnIndex(1);
                if (styled)
                {
                    KawaiiTheme.BadgeItem(KawaiiTheme.Badge.BrokenHeart, KawaiiTheme.Missed, "Missed", Scale);
                    ImGui.SameLine();
                }

                ImGui.PushStyleColor(ImGuiCol.Text, styled ? KawaiiTheme.Missed : ColMissed);
                ImGui.AlignTextToFramePadding();
                ImGui.TextUnformatted(remaining.Key);
                ImGui.PopStyleColor();

                ImGui.TableSetColumnIndex(2);
                if (ctrlHeld)
                {
                    if (RemoveButton($"missed-{remaining.Key}", styled) && ImGui.GetIO().KeyCtrl)
                    {
                        plugin.DoteState.Ignore(remaining.Key);
                    }
                }
                else
                {
                    ImGui.TextUnformatted(" ");
                }
            }
        }

        if (styled && rowsDrawn == 0)
        {
            KawaiiTheme.DrawEmptyState(tableMin + new Vector2(0, ImGui.GetTextLineHeight() + (ImGui.GetStyle().CellPadding.Y * 2)), tableMax, Scale);
        }

        ImGui.EndTable();
    }

    /// <summary>"Remove" action shown instead of Target and Dote while Control is held.</summary>
    private bool RemoveButton(string id, bool styled)
    {
        var height = ImGui.GetFrameHeight();
        var size = new Vector2(height + (20 * Scale), height);

        if (styled)
        {
            ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize, 1.5f * Scale);
        }

        var pressed = ImGui.Button($"##remove{id}", size);

        if (styled)
        {
            ImGui.PopStyleVar();
        }

        var hovered = ImGui.IsItemHovered();
        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        var icon = FontAwesomeIcon.EyeSlash.ToIconString();
        var fontSize = ImGui.GetFontSize();
        var iconFont = UiBuilder.IconFont;
        ImGui.PushFont(iconFont);
        var textSize = ImGui.CalcTextSize(icon);
        ImGui.PopFont();
        var pos = new Vector2(
            min.X + (((max.X - min.X) - textSize.X) * 0.5f),
            min.Y + (((max.Y - min.Y) - textSize.Y) * 0.5f));
        ImGui.GetWindowDrawList().AddText(iconFont, fontSize, pos, ImGui.GetColorU32(ImGuiCol.Text), icon);

        if (hovered)
        {
            ImGui.BeginTooltip();
            ImGui.TextUnformatted("Ignore character for now");
            ImGui.EndTooltip();
        }

        return pressed;
    }

    private static Vector4 StateColor(DoteState state) => state switch
    {
        DoteState.Mutual      => ColMutual,
        DoteState.DotedThem   => ColDotedThem,
        DoteState.TheyDotedMe => ColTheyDotedMe,
        _                     => ColNone
    };

    private static string StateLabel(DoteState state) => state switch
    {
        DoteState.Mutual      => "Mutual",
        DoteState.DotedThem   => "I Doted",
        DoteState.TheyDotedMe => "Doted me",
        _                     => "None"
    };
}
