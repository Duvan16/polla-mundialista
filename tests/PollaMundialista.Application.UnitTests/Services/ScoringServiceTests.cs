using FluentAssertions;
using PollaMundialista.Application.Services;
using PollaMundialista.Domain.Entities;
using Xunit;

namespace PollaMundialista.Application.UnitTests.Services;

public class ScoringServiceTests
{
    private readonly ScoringService _scoring = new();

    private static (Match match, Prediction pred) Setup(int predH, int predA, int actualH, int actualA)
    {
        var user = User.Create("alice", "a@b.com", "hash");
        var match = Match.Create("BRA", "ARG", "A", DateTime.UtcNow);
        var pred = Prediction.Create(user, match, predH, predA);
        match.SetResult(actualH, actualA);
        return (match, pred);
    }

    [Fact]
    public void Exact_score_returns_3_points()
    {
        var (match, pred) = Setup(2, 1, 2, 1);
        _scoring.Calculate(pred, match).Should().Be(3);
    }

    [Fact]
    public void Correct_winner_but_wrong_score_returns_1_point()
    {
        var (match, pred) = Setup(3, 1, 2, 1);
        _scoring.Calculate(pred, match).Should().Be(1);
    }

    [Fact]
    public void Correct_draw_but_wrong_score_returns_1_point()
    {
        var (match, pred) = Setup(1, 1, 2, 2);
        _scoring.Calculate(pred, match).Should().Be(1);
    }

    [Fact]
    public void Wrong_outcome_returns_0_points()
    {
        var (match, pred) = Setup(1, 2, 2, 1);
        _scoring.Calculate(pred, match).Should().Be(0);
    }

    [Fact]
    public void Returns_0_if_match_not_finished()
    {
        var user = User.Create("alice", "a@b.com", "hash");
        var match = Match.Create("BRA", "ARG", "A", DateTime.UtcNow);
        var pred = Prediction.Create(user, match, 2, 1);
        _scoring.Calculate(pred, match).Should().Be(0);
    }
}
