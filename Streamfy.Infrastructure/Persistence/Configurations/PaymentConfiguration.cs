using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Streamfy.Infrastructure.Persistence.Configurations;

public class PaymentConfiguration
    : IEntityTypeConfiguration<Streamfy.Domain.Entities.Payment>
{
    public void Configure(EntityTypeBuilder<Streamfy.Domain.Entities.Payment> builder)
    {
        builder.HasKey(p => p.Id);

        builder.HasOne(p => p.Subscription)
               .WithMany()
               .HasForeignKey(p => p.SubscriptionId)
               .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(p => p.User)
               .WithMany()
               .HasForeignKey(p => p.UserId)
               .OnDelete(DeleteBehavior.NoAction);
    }
}