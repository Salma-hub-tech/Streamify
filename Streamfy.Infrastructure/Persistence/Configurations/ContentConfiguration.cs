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
    public class ContentConfiguration : IEntityTypeConfiguration<Content>
    {
        public void Configure(EntityTypeBuilder<Content> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Title)
               .IsRequired()
               .HasMaxLength(250);

            builder.Property(c => c.Description)
                   .HasMaxLength(2000);

            builder.Property(c => c.ThumbnailUrl)
               .HasMaxLength(2048)
               .IsRequired();

            builder.Property(c => c.Type)
                   .IsRequired();
        }
    }
}
