namespace MatchZy
{
    // Ready / unready typed with "!" or "/" ("!r", "/ready"...). CounterStrikeSharp runs these commands itself only when the
    // character is one of its chat triggers (core.json); MatchZy runs them otherwise.
    // This file must not depend on CounterStrikeSharp so that it can be unit tested (see tests/).
    public static class ReadyChatLogic
    {
        private static readonly HashSet<string> ReadyCommands = new() { "r", "ready" };
        private static readonly HashSet<string> UnreadyCommands = new() { "ur", "unready", "notready" };

        // True for a ready command, false for an unready command, null when MatchZy has nothing to run: any other message, or a
        // command that CounterStrikeSharp runs. chatTriggers: the triggers set in CounterStrikeSharp. Capitals are accepted
        // ("!R"); CounterStrikeSharp only knows the commands in lower case.
        public static bool? CommandToRun(string? message, IEnumerable<string> chatTriggers)
        {
            string text = (message ?? "").Trim();
            if (text.Length < 2 || (text[0] != '!' && text[0] != '/')) return null;
            string typed = text[1..];
            string command = typed.ToLowerInvariant();
            bool? ready = ReadyCommands.Contains(command) ? true : UnreadyCommands.Contains(command) ? false : null;
            if (ready == null) return null;
            bool runByCounterStrikeSharp = typed == command && chatTriggers.Contains(text[..1]);
            return runByCounterStrikeSharp ? null : ready;
        }
    }
}
