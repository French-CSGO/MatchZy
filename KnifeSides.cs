using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;

namespace MatchZy
{
    public partial class MatchZy
    {
        // Side of each player (SteamID) when the knife round ended.
        private readonly Dictionary<ulong, int> knifePlayedSides = new();

        private int GetKnifeSide(CCSPlayerController player)
        {
            int matchSide = isMatchSetup ? (int)GetPlayerTeam(player) : 0;
            int playedSide = isSideSelectionPhase ? knifePlayedSides.GetValueOrDefault(player.SteamID) : 0;
            return KnifeLogic.PlayerSide(matchSide, playedSide, player.TeamNum);
        }

        private void RememberKnifeSides()
        {
            knifePlayedSides.Clear();
            foreach (var player in playerData.Values)
            {
                if (!IsPlayerValid(player) || !KnifeLogic.IsPlayingSide(player.TeamNum)) continue;
                knifePlayedSides[player.SteamID] = player.TeamNum;
                int side = GetKnifeSide(player);
                if (side != player.TeamNum) Log($"[KNIFE OVER] {player.PlayerName} played on side {player.TeamNum} but their team is on side {side}.");
            }
        }

        // Puts back the players who were moved to the other side while the winners choose. Spectators are left alone.
        private void RestoreKnifeSides()
        {
            if (!isSideSelectionPhase) return;
            foreach (var player in playerData.Values.ToList())
            {
                if (!IsPlayerValid(player) || !KnifeLogic.IsPlayingSide(player.TeamNum)) continue;
                int side = GetKnifeSide(player);
                if (side == player.TeamNum) continue;
                Log($"[KNIFE SIDES] {player.PlayerName} was moved to side {player.TeamNum} before the choice, putting them back on side {side}.");
                SwitchPlayerTeam(player, (CsTeam)side);
            }
        }

        // Whether this player can choose the side. Tells the others who can.
        private bool CanChooseKnifeSide(CCSPlayerController player)
        {
            if (GetKnifeSide(player) == knifeWinner) return true;
            PrintToPlayerChat(player, Localizer["matchzy.knife.onlywinner", knifeWinnerName]);
            return false;
        }
    }
}
