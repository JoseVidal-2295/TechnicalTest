using CustomerManagement.Domain.Invoicing;

namespace CustomerManagement.UnitTests.Domain;

public class TaxRateTests
{
    [Theory]
    [InlineData(100.00, 18.00)]
    [InlineData(10.25, 1.85)]   // 1.845 rounds away from zero
    [InlineData(0.00, 0.00)]
    public void Standard_rate_charges_18_percent_rounded_to_cents(decimal amount, decimal expectedTax)
    {
        Assert.Equal(expectedTax, TaxRate.Standard.CalculateTax(amount));
    }

    [Fact]
    public void Reduced_rate_charges_16_percent()
    {
        Assert.Equal(16.00m, TaxRate.Reduced.CalculateTax(100m));
    }

    [Fact]
    public void Exempt_rate_charges_no_tax()
    {
        Assert.Equal(0m, TaxRate.Exempt.CalculateTax(250m));
    }
}
