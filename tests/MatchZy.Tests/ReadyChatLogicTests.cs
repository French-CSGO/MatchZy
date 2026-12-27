using MatchZy;

namespace MatchZy.Tests;

public class ReadyChatLogicTests
{
    private static readonly string[] NoTrigger = { };
    private static readonly string[] Default = { "!", "/" };

    [Theory]
    [InlineData("!r", true)]
    [InlineData("!ready", true)]
    [InlineData("/r", true)]
    [InlineData(" !READY ", true)]
    [InlineData("!ur", false)]
    [InlineData("!unready", false)]
    [InlineData("/notready", false)]
    [InlineData(".r", null)]          // handled with the other "." commands
    [InlineData("r", null)]
    [InlineData("!", null)]
    [InlineData("!r please", null)]
    [InlineData("!restart", null)]
    [InlineData("", null)]
    [InlineData(null, null)]
    public void RunsTheCommandWithoutTrigger(string? message, bool? expected) =>
        Assert.Equal(expected, ReadyChatLogic.CommandToRun(message, NoTrigger));

    [Theory]
    [InlineData("!r")]
    [InlineData("/ready")]
    [InlineData("!unready")]
    public void LeavesTheCommandToCounterStrikeSharp(string message) =>
        Assert.Null(ReadyChatLogic.CommandToRun(message, Default));

    [Fact]
    public void ChecksTheTriggerThatWasTyped()
    {
        Assert.Null(ReadyChatLogic.CommandToRun("/r", new[] { "/" }));
        Assert.True(ReadyChatLogic.CommandToRun("!r", new[] { "/" }));
    }

    [Fact]
    public void RunsCapitalsEvenWithTheTrigger() => Assert.True(ReadyChatLogic.CommandToRun("!R", Default));
}
