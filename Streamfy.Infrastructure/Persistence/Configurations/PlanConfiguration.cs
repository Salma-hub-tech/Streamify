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
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
               .IsRequired()
               .HasMaxLength(50); 

            builder.Property(p => p.Price)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)"); 

            builder.Property(p => p.DurationInDays)
                   .IsRequired();

            builder.Property(p => p.Quality)
                   .IsRequired()
                   .HasMaxLength(30); 
        }
    }
}
