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
    public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
    {
        public void Configure(EntityTypeBuilder<Subscription> builder)
        {
            builder.HasKey(s => s.Id);

            builder.HasOne(s => s.User)
               .WithMany(u => u.Subscriptions)
               .HasForeignKey(s => s.UserId)
               .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(s => s.Plan)
               .WithMany(p => p.Subscriptions)
               .HasForeignKey(s => s.PlanId)
               .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
