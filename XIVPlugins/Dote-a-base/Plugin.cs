using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using DoteTracker.Windows;
using DoteTracker.Data;
using DoteTracker.Hooks;
using DoteTracker.Theme;
using DoteTracker.Utils;
using System;

namespace DoteTracker;

public sealed class Plugin : IDalamudPlugin
{
    // -------------------------------------------------------------------------
    // Service injection (Dalamud API 14)
    // -------------------------------------------------------------------------

    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static IObjectTable           ObjectTable      { get; private set; } = null!;
    [PluginService] internal static IClientState           ClientState      { get; private set; } = null!;
    [PluginService] internal static IChatGui               ChatGui          { get; private set; } = null!;
    [PluginService] internal static ITargetManager         TargetManager    { get; private set; } = null!;
    [PluginService] internal static ICommandManager        CommandManager   { get; private set; } = null!;
    [PluginService] internal static IPluginLog             PluginLog        { get; private set; } = null!;

    // -------------------------------------------------------------------------
    // Plugin state
    // -------------------------------------------------------------------------

    private const string CommandName = "/dotetracker";

    public  Configuration    Configuration { get; init; }
    internal DoteTrackerState DoteState    { get; } = new();

    private readonly WindowSystem windowSystem = new("DoteTracker");
    private readonly MainWindow   mainWindow;
    private readonly SettingsWindow settingsWindow;

    public EmoteReaderHooks EmoteReaderHooks { get; init; }
    public EmoteQueue EmoteQueue { get; init; }

    private readonly DtrManager dtrManager;

    internal DoteAllRunner DoteAll { get; }

    private KawaiiFont? font;
    private bool fontFailed;

    /// <summary>
    /// The Strawberry Milk font, or null when the "Use custom font" setting is off or the font could not be
    /// created (the windows then keep Dalamud's font). Created on first use, so nothing is loaded while the
    /// setting is off. Windows push it themselves.
    /// </summary>
    internal KawaiiFont? Font
    {
        get
        {
            if (!Configuration.UseCustomFont)
            {
                return null;
            }

            if (font == null && !fontFailed)
            {
                try
                {
                    font = new KawaiiFont();
                }
                catch (Exception ex)
                {
                    // Not fatal, and not retried every frame.
                    fontFailed = true;
                    PluginLog.Warning(ex, "[Dote-a-base] Could not create the Strawberry Milk font.");
                }
            }

            return font;
        }
    }

    /// <summary>
    /// Whether a kawaii style scope (one of the kawaii styles) is pushed for the current frame. Windows must use this, not the
    /// setting itself, so a style change mid-frame cannot make a window draw styled widgets without the scope.
    /// </summary>
    internal bool StyleActive { get; private set; }

    /// <summary>The current local time. The one place the plugin asks for it, so the season can be tested.</summary>
#if DEBUG
    internal static DateTime Now => DebugClock.Now;
#else
    internal static DateTime Now => DateTime.Now;
#endif

    // -------------------------------------------------------------------------
    // Lifecycle
    // -------------------------------------------------------------------------

    public Plugin()
    {
        Configuration = PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();

        // Bring the style in line with the date before anything is drawn (see SeasonalStyle).
        if (SeasonalStyle.Apply(Configuration, Now))
        {
            Configuration.Save();
        }

        PluginServices.Initialize(PluginInterface);

        EmoteReaderHooks = new EmoteReaderHooks();

        var uncovered = KawaiiTheme.UncoveredSlots();
        if (uncovered.Length > 0)
            PluginLog.Warning("[Dote-a-base] Strawberry Milk does not cover these ImGui colour slots: {Slots}", string.Join(", ", uncovered));

        DoteAll = new DoteAllRunner(Configuration);

        mainWindow = new MainWindow(this);
        windowSystem.AddWindow(mainWindow);

        settingsWindow = new SettingsWindow(this);
        windowSystem.AddWindow(settingsWindow);

        CommandManager.AddHandler(CommandName, new CommandInfo(OnCommand)
        {
            HelpMessage = "Toggle the Dote-a-base window."
        });

        PluginInterface.UiBuilder.Draw       += DrawUI;
        PluginInterface.UiBuilder.OpenMainUi += ToggleMainUI;
        PluginInterface.UiBuilder.OpenConfigUi += ToggleConfigUI;

        if (Configuration.ShowUI)
            mainWindow.IsOpen = true;

        EmoteQueue = new EmoteQueue(this);

        PluginLog.Information("[Dote-a-base] Plugin loaded.");

        dtrManager = new DtrManager(this);
    }

    public void Dispose()
    {
        // Persist window visibility preference before unloading
        Configuration.ShowUI = mainWindow.IsOpen;
        Configuration.Save();

        PluginInterface.UiBuilder.Draw       -= DrawUI;
        PluginInterface.UiBuilder.OpenMainUi -= ToggleMainUI;
        PluginInterface.UiBuilder.OpenConfigUi -= ToggleConfigUI;

        windowSystem.RemoveAllWindows();
        mainWindow.Dispose();
        font?.Dispose();

        CommandManager.RemoveHandler(CommandName);

        DoteAll.Dispose();
        EmoteReaderHooks.Dispose();

        PluginLog.Information("[Dote-a-base] Plugin unloaded.");

        dtrManager.Dispose();
    }

    // -------------------------------------------------------------------------
    // Handlers
    // -------------------------------------------------------------------------

    private void OnCommand(string command, string args)
    {
#if DEBUG
        const string debugDate = "debugdate";
        if (args.TrimStart().StartsWith(debugDate, StringComparison.OrdinalIgnoreCase))
        {
            ChatGui.Print(DebugClock.Handle(Configuration, args.TrimStart()[debugDate.Length..]));
            return;
        }
#endif
        mainWindow.Toggle();
    }

    private void DrawUI()
    {
        // Cheap, so every frame: this is how the season starts and ends while the game is running.
        if (SeasonalStyle.Apply(Configuration, Now))
        {
            Configuration.Save();
        }

        // Read the setting once: the same value decides the push and the pop, even if it changes mid-frame.
        var palette = PaletteFor(Configuration.Style);
        var styled = palette != null;
        StyleActive = styled;
        if (styled)
        {
            KawaiiTheme.Push(palette!);
        }

        try
        {
            windowSystem.Draw();
        }
        catch (Exception ex)
        {
            // No Pop on the failure path: after an exception the style stack is in an unknown state,
            // and popping the expected count could crash the client. Log and let Dalamud deal with it.
            PluginLog.Error(ex, "[Dote-a-base] Drawing failed ({State}); style scope left as is.", KawaiiTheme.Describe());
            throw;
        }

        if (styled)
        {
            KawaiiTheme.Pop();
        }
    }

    /// <summary>The palette of a kawaii style, or null for the Default style (and for any unknown value).</summary>
    private static KawaiiPalette? PaletteFor(UiStyle style) => style switch
    {
        UiStyle.StrawberryMilk => KawaiiPalette.StrawberryMilk,
        UiStyle.BlackberryMilk => KawaiiPalette.BlackberryMilk,
        UiStyle.HotCaramelMilk => KawaiiPalette.HotCaramelMilk,
        UiStyle.SantasMistletoeMilk => KawaiiPalette.SantasMistletoeMilk,
        _ => null,
    };

    internal void ToggleMainUI() => mainWindow.Toggle();
    internal void ToggleConfigUI() => settingsWindow.Toggle();

}
