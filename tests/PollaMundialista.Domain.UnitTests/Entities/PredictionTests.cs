using FluentAssertions;
using PollaMundialista.Domain.Entities;
using PollaMundialista.Domain.Exceptions;
using Xunit;

namespace PollaMundialista.Domain.UnitTests.Entities;

public class PredictionTests
{
    private static User SampleUser() => User.Create("alice", "a@b.com", "hash");
    private static Match SampleMatch() => Match.Create("BRA", "ARG", "A", DateTime.UtcNow.AddHours(1));

    [Fact]
    public void Create_returns_prediction_with_user_and_match_ids()
    {
        var user = SampleUser();
        var match = SampleMatch();

        var prediction = Prediction.Create(user, match, 2, 1);

        prediction.UserId.Should().Be(user.Id);
        prediction.MatchId.Should().Be(match.Id);
        prediction.PredictedHomeScore.Should().Be(2);
        prediction.PredictedAwayScore.Should().Be(1);
    }

    [Fact]
    public void Create_throws_when_match_is_finished()
    {
        var user = SampleUser();
        var match = SampleMatch();
        match.SetResult(0, 0);

        var act = () => Prediction.Create(user, match, 1, 0);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Update_throws_when_match_is_finished()
    {
        var user = SampleUser();
        var match = SampleMatch();
        var prediction = Prediction.Create(user, match, 1, 1);

        match.SetResult(0, 0);

        var act = () => prediction.Update(2, 2);
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Create_rejects_negative_scores()
    {
        var act = () => Prediction.Create(SampleUser(), SampleMatch(), -1, 0);
        act.Should().Throw<DomainException>();
    }
}
