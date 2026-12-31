using Dalamud.Game.Gui.Dtr;
using Dalamud.Plugin.Services;
using Dalamud.Game.Text.SeStringHandling;
using System;
using System.Linq;

namespace DoteTracker.Utils
{
    public sealed class DtrManager : IDisposable
    {
        private const string PLUGIN_ICON = "\u2665";
        private const int DTR_BAR_ENTRY_COLOUR = 578;
        private readonly IDtrBarEntry dtrBarEntry;
        private readonly Plugin plugin;
        private int lastMissedDotesCount = int.MinValue;
        private SeString lastDtrBarEntryText;

        public DtrManager(Plugin plugin)
        {
            this.plugin = plugin;

            this.lastDtrBarEntryText = this.BuildDtrEntryText(int.MinValue);
            this.dtrBarEntry = PluginServices.DtrBar.Get("Dote-a-base", this.lastDtrBarEntryText);
            this.dtrBarEntry.Tooltip = string.Format("Dotes missed: {0}", "-");
            this.dtrBarEntry.OnClick += DtrOnClick;

            PluginServices.Framework.Update += OnFrameworkUpdate;
        }

        public void Dispose()
        {
            PluginServices.Framework.Update -= OnFrameworkUpdate;

            this.dtrBarEntry.OnClick -= DtrOnClick;
            this.dtrBarEntry.Dispose();
        }

        private void DtrOnClick(DtrInteractionEvent eventData)
        {
            if (eventData.ClickType == MouseClickType.Left || eventData.ClickType == MouseClickType.Right)
            {
                this.plugin.ToggleMainUI();
            }
        }

        private void OnFrameworkUpdate(IFramework framework)
        {
            if (!this.plugin.Configuration.ShowDtrEntry || PluginServices.ClientState.IsPvP)
            {
                this.dtrBarEntry.Shown = false;
                return;
            }
            else
            {
                this.dtrBarEntry.Shown = true;
            }

            int missedDotesCount = this.plugin.DoteState.DoteRoster.Where(x => x.Value == DoteState.TheyDotedMe).Count();
            if (missedDotesCount == this.lastMissedDotesCount)
            {
                return;
            }

            this.lastDtrBarEntryText = this.BuildDtrEntryText(missedDotesCount);
            this.dtrBarEntry.Text = this.lastDtrBarEntryText;
            this.dtrBarEntry.Tooltip = string.Format("Dotes missed: {0}", missedDotesCount);
        }

        private SeString BuildDtrEntryText(int missedDotesCount)
        {
            if (missedDotesCount < 0)
            {
                return $"{PLUGIN_ICON} -";
            }

            if (missedDotesCount == 0)
            {
                return $"{PLUGIN_ICON} 0";
            }

            return new SeStringBuilder()
                .AddUiForeground(DTR_BAR_ENTRY_COLOUR)
                .AddText($"{PLUGIN_ICON} {missedDotesCount}")
                .AddUiForegroundOff()
                .Build();
        }
    }
}
