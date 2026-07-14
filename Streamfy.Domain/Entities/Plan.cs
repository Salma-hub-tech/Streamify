namespace Streamfy.Domain.Entities;

public class Plan
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int DurationInDays { get; private set; }
    public string Quality { get; private set; } = string.Empty;

    public ICollection<Subscription> Subscriptions { get; private set; } = new List<Subscription>();

    public Plan(string name, decimal price, int durationInDays, string quality)
    {
        Name = name;
        Price = price;
        DurationInDays = durationInDays;
        Quality = quality;
    }

    public void UpdatePlan(string name, decimal price, int durationInDays, string quality)
    {
        Name = name;
        Price = price;
        DurationInDays = durationInDays;
        Quality = quality;
    }
}