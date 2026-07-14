using Streamfy.Domain.Common;
using System;

namespace Streamfy.Domain.Entities;

public class AdminWallet : BaseEntity
{
    public Guid UserId { get; private set; }
    public decimal Balance { get; private set; } = 0;
    public User? User { get; private set; }

    private AdminWallet() { }

    public AdminWallet(Guid userId)
    {
        UserId = userId;
    }

    public void Credit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive.", nameof(amount));

        Balance += amount;
    }

    public void Debit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive.", nameof(amount));

        if (Balance < amount)
            throw new InvalidOperationException("Insufficient balance.");

        Balance -= amount;
    }
}