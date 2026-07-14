using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Streamfy.Domain.Entities;

namespace Streamfy.Infrastructure.Persistence.Configurations;

public class EpisodeConfiguration : IEntityTypeConfiguration<Episode>
{
    public void Configure(EntityTypeBuilder<Episode> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(e => e.VideoUrl)
            .IsRequired()
            .HasMaxLength(2048);

        builder.Property(e => e.DurationMinutes)
            .IsRequired();

        builder.Property(e => e.EpisodeNumber)
            .IsRequired();

        builder.HasOne(e => e.Season)
            .WithMany(s => s.Episodes)
            .HasForeignKey(e => e.SeasonId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(e => new { e.SeasonId, e.EpisodeNumber })
               .IsUnique();
    }
}