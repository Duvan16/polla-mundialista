using PollaMundialista.Domain.Common;
using PollaMundialista.Domain.Enums;
using PollaMundialista.Domain.Exceptions;

namespace PollaMundialista.Domain.Entities;

public class Match : BaseEntity
{
    public string HomeTeam { get; private set; } = null!;
    public string AwayTeam { get; private set; } = null!;
    public string Group { get; private set; } = null!;
    public DateTime KickoffUtc { get; private set; }
    public MatchStatus Status { get; private set; }
    public int? HomeScore { get; private set; }
    public int? AwayScore { get; private set; }
    public ICollection<Prediction> Predictions { get; private set; } = new List<Prediction>();

    private Match() { }

    public static Match Create(string homeTeam, string awayTeam, string group, DateTime kickoffUtc)
    {
        if (string.IsNullOrWhiteSpace(homeTeam))
            throw new DomainException("HomeTeam is required.");
        if (string.IsNullOrWhiteSpace(awayTeam))
            throw new DomainException("AwayTeam is required.");
        if (string.Equals(homeTeam.Trim(), awayTeam.Trim(), StringComparison.OrdinalIgnoreCase))
            throw new DomainException("HomeTeam and AwayTeam must differ.");
        if (string.IsNullOrWhiteSpace(group))
            throw new DomainException("Group is required.");

        return new Match
        {
            HomeTeam = homeTeam.Trim(),
            AwayTeam = awayTeam.Trim(),
            Group = group.Trim().ToUpperInvariant(),
            KickoffUtc = DateTime.SpecifyKind(kickoffUtc, DateTimeKind.Utc),
            Status = MatchStatus.Scheduled
        };
    }

    public void SetResult(int homeScore, int awayScore)
    {
        if (homeScore < 0 || awayScore < 0)
            throw new DomainException("Scores cannot be negative.");

        HomeScore = homeScore;
        AwayScore = awayScore;
        Status = MatchStatus.Finished;
    }
}
