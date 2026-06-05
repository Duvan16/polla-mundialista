using PollaMundialista.Domain.Common;
using PollaMundialista.Domain.Exceptions;

namespace PollaMundialista.Domain.Entities;

public class Score : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid MatchId { get; private set; }
    public Guid PredictionId { get; private set; }
    public int Points { get; private set; }

    private Score() { }

    public static Score Create(Guid userId, Guid matchId, Guid predictionId, int points)
    {
        if (points < 0)
            throw new DomainException("Points cannot be negative.");

        return new Score
        {
            UserId = userId,
            MatchId = matchId,
            PredictionId = predictionId,
            Points = points
        };
    }
}
