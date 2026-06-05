using FluentAssertions;
using PollaMundialista.Domain.Entities;
using PollaMundialista.Domain.Enums;
using PollaMundialista.Domain.Exceptions;
using Xunit;

namespace PollaMundialista.Domain.UnitTests.Entities;

public class MatchTests
{
    [Fact]
    public void Create_returns_scheduled_match_with_no_score()
    {
        var match = Match.Create("BRA", "ARG", "A", new DateTime(2026, 6, 15, 18, 0, 0, DateTimeKind.Utc));

        match.Status.Should().Be(MatchStatus.Scheduled);
        match.HomeScore.Should().BeNull();
        match.AwayScore.Should().BeNull();
        match.Group.Should().Be("A");
    }

    [Fact]
    public void Create_rejects_identical_teams()
    {
        var act = () => Match.Create("BRA", "BRA", "A", DateTime.UtcNow);
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void SetResult_sets_scores_and_flips_status_to_Finished()
    {
        var match = Match.Create("BRA", "ARG", "A", DateTime.UtcNow);
        match.SetResult(2, 1);

        match.HomeScore.Should().Be(2);
        match.AwayScore.Should().Be(1);
        match.Status.Should().Be(MatchStatus.Finished);
    }

    [Fact]
    public void SetResult_rejects_negative_scores()
    {
        var match = Match.Create("BRA", "ARG", "A", DateTime.UtcNow);
        var act = () => match.SetResult(-1, 0);
        act.Should().Throw<DomainException>();
    }
}
