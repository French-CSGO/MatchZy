namespace MatchZy
{
    // Logic of the veto choice ("veto_choice" in the match config): the team that decides, with .vetostart / .vetoswap,
    // whether it starts the veto or lets the other team start it.
    // This file must not depend on CounterStrikeSharp so that it can be unit tested (see tests/).
    public static class VetoChoiceLogic
    {
        public const string Team1 = "team1";
        public const string Team2 = "team2";
        public const string Rps = "rps";

        public static readonly string[] VetoChoiceValues = { Team1, Team2, Rps, "random" };

        // "random" is accepted as a synonym of "rps". Null for an unknown value.
        public static string? NormalizeVetoChoice(string? value)
        {
            return (value ?? "").Trim().ToLowerInvariant() switch
            {
                Team1 => Team1,
                Team2 => Team2,
                Rps or "random" => Rps,
                _ => null,
            };
        }

        public static string OtherTeam(string team) => team == Team1 ? Team2 : Team1;

        // The veto order to use so that startingTeam acts first. The order itself (a default one or veto_mode) is kept;
        // only the two teams are exchanged, and only when needed.
        public static List<string> WithStartingTeam(IEnumerable<string> banOrder, string startingTeam)
        {
            List<string> order = banOrder.ToList();
            string? first = order.Select(TeamOf).FirstOrDefault(team => team != null);
            if (first == null || first == startingTeam) return order;
            return order.Select(step => TeamOf(step) is string team ? OtherTeam(team) + step[team.Length..] : step).ToList();
        }

        // The team of a step such as "team1_ban", or null.
        private static string? TeamOf(string step)
        {
            if (step.StartsWith(Team1 + "_")) return Team1;
            return step.StartsWith(Team2 + "_") ? Team2 : null;
        }
    }
}
