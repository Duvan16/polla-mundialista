using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PollaMundialista.Domain.Entities;

namespace PollaMundialista.Infrastructure.Persistence.Configurations;

public class MatchConfiguration : IEntityTypeConfiguration<Match>
{
    public void Configure(EntityTypeBuilder<Match> builder)
    {
        builder.ToTable("Matches");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.HomeTeam).IsRequired().HasMaxLength(64);
        builder.Property(m => m.AwayTeam).IsRequired().HasMaxLength(64);
        builder.Property(m => m.Group).IsRequired().HasMaxLength(8);
        builder.Property(m => m.KickoffUtc).IsRequired();
        builder.Property(m => m.Status).HasConversion<int>().IsRequired();
        builder.Property(m => m.HomeScore);
        builder.Property(m => m.AwayScore);
        builder.Property(m => m.CreatedAtUtc).IsRequired();

        builder.HasMany(m => m.Predictions)
            .WithOne(p => p.Match)
            .HasForeignKey(p => p.MatchId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(m => new { m.Group, m.KickoffUtc });
    }
}
