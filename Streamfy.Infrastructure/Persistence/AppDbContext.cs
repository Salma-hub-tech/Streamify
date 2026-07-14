using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Streamfy.Application.Common.Interfaces;
using Streamfy.Domain.Entities;

namespace Streamfy.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>, IApplicationDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Content> Contents { get; set; }
    public DbSet<Episode> Episodes { get; set; }
    public DbSet<Plan> Plans { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<Season> Seasons { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }
    public DbSet<AdminWallet> AdminWallets { get; set; }
    public DbSet<Payment> Payments { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        builder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
        });

        builder.Entity<IdentityRole<Guid>>(entity =>
        {
            entity.ToTable("Roles");
        });

        // Soft Delete Global Query Filter
        builder.Entity<Content>()
               .HasQueryFilter(c => !c.IsDeleted);
    }
}