using MatchZy;
using Xunit;

public class KnifeLogicTests
{
    [Theory]
    [InlineData(2, 100, 1, 100, 2)] // more alive beats more health
    [InlineData(0, 0, 1, 5, 3)]
    [InlineData(5, 400, 5, 401, 3)]
    [InlineData(5, 401, 5, 400, 2)]
    public void WinnerIsTheSideWithMoreAliveThenMoreHealth(int tAlive, int tHealth, int ctAlive, int ctHealth, int expected)
        => Assert.Equal(expected, KnifeLogic.Winner(tAlive, tHealth, ctAlive, ctHealth));

    [Fact]
    public void NoWinnerWhenEverythingIsEqual() => Assert.Null(KnifeLogic.Winner(5, 500, 5, 500));

    [Theory]
    [InlineData(2, 3, 3, 2)] // on the wrong side for the whole round: the team of the match config counts
    [InlineData(0, 3, 2, 3)] // no match config, moved after the round
    [InlineData(0, 0, 2, 2)] // joined after the round
    [InlineData(1, 0, 1, 1)] // spectator of the match config
    public void SideDoesNotFollowAPlayerWhoWasMoved(int matchSide, int playedSide, int currentSide, int expected)
        => Assert.Equal(expected, KnifeLogic.PlayerSide(matchSide, playedSide, currentSide));
}
