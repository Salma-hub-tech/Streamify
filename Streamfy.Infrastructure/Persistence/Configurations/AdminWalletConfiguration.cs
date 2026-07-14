using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Streamfy.Domain.Entities;

namespace Streamfy.Infrastructure.Persistence.Configurations;

public class AdminWalletConfiguration : IEntityTypeConfiguration<AdminWallet>
{
    public void Configure(EntityTypeBuilder<AdminWallet> builder)
    {
        builder.ToTable("AdminWallets");

        builder.HasKey(w => w.Id);

        builder.Property(w => w.Balance)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasOne(w => w.User)
            .WithOne(u => u.AdminWallet)
            .HasForeignKey<AdminWallet>(w => w.UserId)
            .OnDelete(DeleteBehavior.Cascade); 
    }
}