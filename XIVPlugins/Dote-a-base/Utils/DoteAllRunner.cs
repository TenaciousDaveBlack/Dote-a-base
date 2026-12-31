// Queue-and-tick approach modelled on DoteRunner from https://github.com/bimilbimil/DoteAll
using Dalamud.Game.ClientState.Conditions;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DoteTracker.Utils
{
    /// <summary>
    /// Dotes a fixed queue of characters, one at a time, on the framework thread: target, wait for the target
    /// to register, dote, then wait the configured delay. The target stays on the character during the delay,
    /// because the emote hook credits an outgoing dote to whoever is targeted when the emote fires.
    /// </summary>
    internal sealed class DoteAllRunner : IDisposable
    {
        public const float MinDelaySeconds = 1.0f;
        public const float MaxDelaySeconds = 10.0f;

        private const ushort DoteEmoteId = 146;
        private const int TargetSettleMs = 250;
        private const int MaxExtraDelayMs = 250;

        private enum Step { Target, Emote }

        private readonly Configuration configuration;
        private readonly Queue<ulong> queue = new();
        private ulong currentId;
        private Step step;
        private DateTime nextActionAt;
        private ulong? originalTargetId;

        public bool IsRunning { get; private set; }

        /// <summary>True after Stop, while the last delay runs out.</summary>
        public bool IsStopping { get; private set; }

        /// <summary>Characters not processed yet.</summary>
        public int Remaining => queue.Count + (step == Step.Emote ? 1 : 0);

        public DoteAllRunner(Configuration configuration)
        {
            this.configuration = configuration;
            PluginServices.Framework.Update += OnUpdate;
        }

        // Only unsubscribes: unloading must not touch the target or the chat.
        public void Dispose()
        {
            PluginServices.Framework.Update -= OnUpdate;
        }

        /// <summary>Starts a run over a snapshot of game object ids, in the order given.</summary>
        public void Start(IEnumerable<ulong> gameObjectIds)
        {
            if (IsRunning)
            {
                return;
            }

            var reason = BlockedReason();
            if (reason != null)
            {
                PrintError($"Can't dote all: {reason}.");
                return;
            }

            queue.Clear();
            foreach (var id in gameObjectIds.Distinct())
            {
                queue.Enqueue(id);
            }

            if (queue.Count == 0)
            {
                return;
            }

            originalTargetId = Plugin.TargetManager.Target?.GameObjectId;
            step = Step.Target;
            nextActionAt = DateTime.MinValue;
            IsStopping = false;
            IsRunning = true;
        }

        /// <summary>
        /// Sends no more dotes. The run ends, and the target is restored, once a delay already running is over.
        /// </summary>
        public void Stop()
        {
            if (!IsRunning)
            {
                return;
            }

            queue.Clear();
            IsStopping = true;

            // Targeted but not doted yet: there is no emote to wait for.
            if (step == Step.Emote)
            {
                step = Step.Target;
                nextActionAt = DateTime.MinValue;
            }
        }

        /// <summary>Why doting is not possible right now, or null when it is.</summary>
        private static unsafe string? BlockedReason()
        {
            var condition = PluginServices.Condition;

            if (Plugin.ObjectTable.LocalPlayer == null)
            {
                return "you are not logged in";
            }

            if (condition[ConditionFlag.BetweenAreas] || condition[ConditionFlag.BetweenAreas51])
            {
                return "you are changing areas";
            }

            if (condition[ConditionFlag.WatchingCutscene]
                || condition[ConditionFlag.WatchingCutscene78]
                || condition[ConditionFlag.OccupiedInCutSceneEvent])
            {
                return "you are in a cutscene";
            }

            if (condition[ConditionFlag.InCombat])
            {
                return "you are in combat";
            }

            if (condition[ConditionFlag.BoundByDuty] || PluginServices.ClientState.IsPvP)
            {
                return "it is disabled in duties and PvP";
            }

            var uiState = UIState.Instance();
            if (uiState != null && !uiState->IsEmoteUnlocked(DoteEmoteId))
            {
                return "you have not unlocked /dote";
            }

            return null;
        }

        private void OnUpdate(IFramework framework)
        {
            if (!IsRunning)
            {
                return;
            }

            try
            {
                var reason = BlockedReason();
                if (reason != null)
                {
                    // The target is left alone, so that it cannot change under the player in combat.
                    End();
                    PrintError($"Dote all cancelled: {reason}.");
                    return;
                }

                if (DateTime.UtcNow < nextActionAt)
                {
                    return;
                }

                if (step == Step.Target)
                {
                    TargetNext();
                }
                else
                {
                    DoteCurrent();
                }
            }
            catch (Exception ex)
            {
                PluginServices.PluginLog.Error(ex, "[Dote-a-base] Dote all failed.");
                End();
                PrintError("Dote all stopped because something went wrong, see /xllog.");
            }
        }

        private void TargetNext()
        {
            if (!queue.TryDequeue(out currentId))
            {
                RestoreTarget();
                End();
                return;
            }

            // Looked up each time: the character may have left since the snapshot was taken.
            if (Plugin.ObjectTable.SearchById(currentId) is not IPlayerCharacter player || !player.IsTargetable)
            {
                return;
            }

            Plugin.TargetManager.Target = player;
            step = Step.Emote;
            nextActionAt = DateTime.UtcNow.AddMilliseconds(TargetSettleMs);
        }

        private void DoteCurrent()
        {
            step = Step.Target;

            // Skipped if the target has changed in the meantime.
            if (Plugin.TargetManager.Target?.GameObjectId != currentId)
            {
                return;
            }

            EmoteUtils.SendDote(DoteEmoteId);

            var delay = Math.Clamp(configuration.DoteAllDelaySeconds, MinDelaySeconds, MaxDelaySeconds);
            nextActionAt = DateTime.UtcNow
                .AddSeconds(delay)
                .AddMilliseconds(Random.Shared.Next(MaxExtraDelayMs + 1));
        }

        private void RestoreTarget()
        {
            // Clears the target if there was none before, or if the original one is gone.
            Plugin.TargetManager.Target = originalTargetId is { } id ? Plugin.ObjectTable.SearchById(id) : null;
        }

        private void End()
        {
            queue.Clear();
            step = Step.Target;
            IsStopping = false;
            IsRunning = false;
        }

        private static void PrintError(string message) => Plugin.ChatGui.PrintError(message, "Dote-a-base");
    }
}
