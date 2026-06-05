using PollaMundialista.Domain.Common;
using PollaMundialista.Domain.Enums;
using PollaMundialista.Domain.Exceptions;

namespace PollaMundialista.Domain.Entities;

public class Prediction : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid MatchId { get; private set; }
    public int PredictedHomeScore { get; private set; }
    public int PredictedAwayScore { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    public User User { get; private set; } = null!;
    public Match Match { get; private set; } = null!;

    private Prediction() { }

    public static Prediction Create(User user, Match match, int homeScore, int awayScore)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(match);
        ValidateScores(homeScore, awayScore);

        if (match.Status == MatchStatus.Finished)
            throw new DomainException("Cannot predict on a finished match.");

        return new Prediction
        {
            UserId = user.Id,
            MatchId = match.Id,
            User = user,
            Match = match,
            PredictedHomeScore = homeScore,
            PredictedAwayScore = awayScore,
            UpdatedAtUtc = DateTime.UtcNow
        };
    }

    public void Update(int homeScore, int awayScore)
    {
        ValidateScores(homeScore, awayScore);
        if (Match is not null && Match.Status == MatchStatus.Finished)
            throw new DomainException("Cannot update a prediction after the match is finished.");

        PredictedHomeScore = homeScore;
        PredictedAwayScore = awayScore;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private static void ValidateScores(int homeScore, int awayScore)
    {
        if (homeScore < 0 || awayScore < 0)
            throw new DomainException("Predicted scores cannot be negative.");
    }
}
