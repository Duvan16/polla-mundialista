using PollaMundialista.Domain.Entities;

namespace PollaMundialista.Application.Common.Interfaces;

public interface IScoringService
{
    int Calculate(Prediction prediction, Match match);
}
