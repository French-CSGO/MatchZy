namespace MatchZy
{
    // Winner of the knife round, and the side of a player for it.
    // This file must not depend on CounterStrikeSharp so that it can be unit tested (see tests/).
    public static class KnifeLogic
    {
        public const int Terrorist = 2;
        public const int CounterTerrorist = 3;

        // Side (2 = T, 3 = CT) with the most players alive, then with the most health. Null when nothing separates them.
        public static int? Winner(int tAlive, int tHealth, int ctAlive, int ctHealth)
        {
            if (ctAlive != tAlive) return ctAlive > tAlive ? CounterTerrorist : Terrorist;
            if (ctHealth != tHealth) return ctHealth > tHealth ? CounterTerrorist : Terrorist;
            return null;
        }

        // Side a player counts for. The game can move a player between the end of the round and the choice of the side, so the
        // side they are on right now comes last: first the side of their team in the match config, then the one they played on.
        public static int PlayerSide(int matchSide, int playedSide, int currentSide)
        {
            if (IsPlayingSide(matchSide)) return matchSide;
            return IsPlayingSide(playedSide) ? playedSide : currentSide;
        }

        public static bool IsPlayingSide(int side) => side is Terrorist or CounterTerrorist;
    }
}
