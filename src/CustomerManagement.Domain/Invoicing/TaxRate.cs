namespace CustomerManagement.Domain.Invoicing;

/// <summary>
/// ITBIS (Dominican Republic VAT) rates supported when invoicing.
/// </summary>
public sealed record TaxRate
{
    public static readonly TaxRate Standard = new("I1", "Standard", 18m);
    public static readonly TaxRate Reduced = new("I2", "Reduced", 16m);
    public static readonly TaxRate Exempt = new("E", "Exempt", 0m);

    private TaxRate(string code, string name, decimal percentage)
    {
        Code = code;
        Name = name;
        Percentage = percentage;
    }

    public static IReadOnlyList<TaxRate> All { get; } = [Standard, Reduced, Exempt];

    public string Code { get; }

    public string Name { get; }

    public decimal Percentage { get; }

    public decimal CalculateTax(decimal taxableAmount) =>
        Math.Round(taxableAmount * Percentage / 100m, 2, MidpointRounding.AwayFromZero);

    public override string ToString() => $"{Code} - {Name} ({Percentage:0.##}%)";
}
