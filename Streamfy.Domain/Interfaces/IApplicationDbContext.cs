using Microsoft.EntityFrameworkCore;
using Streamfy.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Streamfy.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; set; } 
    DbSet<Plan> Plans { get; set; }
    DbSet<Subscription> Subscriptions { get; set; }
    DbSet<Content> Contents { get; set; }
    DbSet<Episode> Episodes { get; set; }
    DbSet<Season> Seasons { get; set; }
    DbSet<Payment> Payments { get; set; }
    DbSet<AdminWallet> AdminWallets { get; set; } 
    DbSet<Review> Reviews { get; set; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}