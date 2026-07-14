using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Streamfy.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Streamfy.Infrastructure.Persistence.Configurations
{
    public class SeasonConfiguration : IEntityTypeConfiguration<Season>
    {
        public void Configure(EntityTypeBuilder<Season> builder)
        {
            builder.HasKey(s=>s.Id);

            builder.Property(s => s.Number)
               .IsRequired();

            builder.HasOne(c=>c.Content)
                   .WithMany(c=>c.Seasons)
                   .HasForeignKey(c=>c.ContentId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
