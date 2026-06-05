using PollaMundialista.Application.Common.Interfaces;
using PollaMundialista.Domain.Entities;
using PollaMundialista.Domain.Enums;

namespace PollaMundialista.Application.Services;

public class ScoringService : IScoringService
{
    public int Calculate(Prediction prediction, Match match)
    {
        ArgumentNullException.ThrowIfNull(prediction);
        ArgumentNullException.ThrowIfNull(match);

        if (match.Status != MatchStatus.Finished || match.HomeScore is null || match.AwayScore is null)
            return 0;

        var actualHome = match.HomeScore.Value;
        var actualAway = match.AwayScore.Value;

        if (prediction.PredictedHomeScore == actualHome &&
            prediction.PredictedAwayScore == actualAway)
            return 3;

        var actualOutcome = Math.Sign(actualHome - actualAway);
        var predictedOutcome = Math.Sign(prediction.PredictedHomeScore - prediction.PredictedAwayScore);

        return actualOutcome == predictedOutcome ? 1 : 0;
    }
}
