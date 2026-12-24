using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace DoteTracker;

public enum DoteState
{
    None,
    DotedThem,    // Local player typed /dote on this person
    TheyDotedMe,  // This person typed /dote on the local player
    Mutual        // Both occurred
}

/// <summary>
/// Holds all tracked dote interactions for the current session and parses
/// incoming chat messages to keep the roster up to date.
/// </summary>
public sealed class DoteTrackerState
{
    // Key: normalised player name (lower-invariant comparison via StringComparer)
    public readonly Dictionary<string, DoteState> DoteRoster =
        new(StringComparer.OrdinalIgnoreCase);

    // Characters hidden from the list for this session only (never saved).
    private readonly HashSet<string> ignored = new(StringComparer.OrdinalIgnoreCase);

    public int IgnoredCount => ignored.Count;

    public bool IsIgnored(string normalizedName) => ignored.Contains(normalizedName);

    public void Ignore(string normalizedName) => ignored.Add(normalizedName);

    public void ClearIgnored() => ignored.Clear();

    // "You dote on John Doe."
    private static readonly Regex OutgoingRegex =
        new(@"You dote on (?<targetName>[A-Za-z'\-\s]+)\.", RegexOptions.Compiled);

    // "Jane Doe dotes on you."
    private static readonly Regex IncomingRegex =
        new(@"(?<sourceName>[A-Za-z'\-\s]+) dotes on you\.", RegexOptions.Compiled);

    // Cross-world icon that sometimes appears in player names from the chat log
    private const char CrossWorldIcon = '\uE05D';

    // -------------------------------------------------------------------------
    // Public API
    // -------------------------------------------------------------------------

    /// <summary>
    /// Strips the cross-world icon, server suffix (e.g. "@Excalibur"), and
    /// surrounding whitespace from a raw name string so names from the chat log
    /// and the ObjectTable compare correctly.
    /// </summary>
    public static string NormalizeName(string name)
    {
        name = name.Replace(CrossWorldIcon.ToString(), string.Empty);
        var atIndex = name.IndexOf('@');
        if (atIndex >= 0)
            name = name[..atIndex];
        return name.Trim();
    }

    /// <summary>Wipes all tracked interactions.</summary>
    public void Clear() => DoteRoster.Clear();

    /// <summary>Returns a snapshot of the current dote roster.</summary>
    public IDictionary<string, DoteState> GetRosterSnapshot() => new Dictionary<string, DoteState>(DoteRoster, DoteRoster.Comparer);

    // -------------------------------------------------------------------------
    // Internals
    // -------------------------------------------------------------------------

    private void UpdateState(string name, bool isOutgoing)
    {
        DoteRoster.TryGetValue(name, out var current);

        DoteRoster[name] = isOutgoing
            ? current == DoteState.TheyDotedMe ? DoteState.Mutual : DoteState.DotedThem
            : current == DoteState.DotedThem   ? DoteState.Mutual : DoteState.TheyDotedMe;
    }
}
