using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Game.Gui.Dtr;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using FFXIVClientStructs;
using FFXIVClientStructs.FFXIV.Client.Game.Character;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Xml.Linq;

namespace DoteTracker.Utils
{
    internal static class PlayerManager
    {
        internal static IEnumerable<IPlayerCharacter> GetNearbyPlayers()
        {
            if (Plugin.ObjectTable.LocalPlayer == null)
            {
                return new List<IPlayerCharacter>();
            }

            return PluginServices.ObjectTable.OfType<IPlayerCharacter>()
                .Where(x => x.GameObjectId != Plugin.ObjectTable.LocalPlayer?.GameObjectId)
                .Where(x => x.Name.TextValue.Length > 0);
        }

        internal static unsafe bool IsPartyMember(IPlayerCharacter player)
        {
            var character = (Character*)player.Address;
            return character->IsPartyMember;
        }

        internal static unsafe bool IsFriend(IPlayerCharacter player)
        {
            var character = (Character*)player.Address;
            return character->IsFriend;
        }
    }
}
