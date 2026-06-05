using Microsoft.EntityFrameworkCore;
using PollaMundialista.Domain.Entities;

namespace PollaMundialista.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Match> Matches { get; }
    DbSet<Prediction> Predictions { get; }
    DbSet<Score> Scores { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
