using MatchZy;
using Xunit;

namespace MatchZy.Tests;

public class VetoChoiceLogicTests
{
    [Theory]
    [InlineData("team1", "team1")]
    [InlineData(" TEAM2 ", "team2")]
    [InlineData("rps", "rps")]
    [InlineData("random", "rps")]
    [InlineData("", null)]
    [InlineData(null, null)]
    [InlineData("team3", null)]
    public void NormalizeVetoChoice(string? value, string? expected) => Assert.Equal(expected, VetoChoiceLogic.NormalizeVetoChoice(value));

    [Fact]
    public void EveryDocumentedValueIsAccepted() => Assert.All(VetoChoiceLogic.VetoChoiceValues, v => Assert.NotNull(VetoChoiceLogic.NormalizeVetoChoice(v)));

    // Whatever veto_first made of the order, the chosen team acts first.
    [Theory]
    [InlineData("team1_ban,team2_ban,team1_pick,team2_pick", "team1", "team1_ban,team2_ban,team1_pick,team2_pick")]
    [InlineData("team1_ban,team2_ban,team1_pick,team2_pick", "team2", "team2_ban,team1_ban,team2_pick,team1_pick")]
    [InlineData("team2_ban,team1_ban", "team1", "team1_ban,team2_ban")]
    [InlineData("team2_ban,team1_ban", "team2", "team2_ban,team1_ban")]
    [InlineData("team1_ban,team1_ban,team2_pick", "team2", "team2_ban,team2_ban,team1_pick")]
    [InlineData("", "team2", "")]
    public void WithStartingTeam(string order, string startingTeam, string expected)
    {
        var steps = order.Split(',', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(expected, string.Join(",", VetoChoiceLogic.WithStartingTeam(steps, startingTeam)));
    }
}
