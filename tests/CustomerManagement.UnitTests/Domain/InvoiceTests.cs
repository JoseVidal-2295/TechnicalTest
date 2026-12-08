using CustomerManagement.Domain.Common;
using CustomerManagement.Domain.Invoicing;

namespace CustomerManagement.UnitTests.Domain;

public class InvoiceTests
{
    private static readonly DateTime Now = new(2026, 1, 15, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Adding_lines_recalculates_the_totals()
    {
        var invoice = new Invoice(customerId: 1, Now);

        invoice.AddLine("A-100", quantity: 2, unitPrice: 50m, TaxRate.Standard);
        invoice.AddLine("B-200", quantity: 1, unitPrice: 100m, TaxRate.Exempt);

        Assert.Equal(200m, invoice.SubTotal);
        Assert.Equal(18m, invoice.TaxTotal);
        Assert.Equal(218m, invoice.Total);
    }

    [Fact]
    public void Removing_a_line_updates_the_totals()
    {
        var invoice = new Invoice(customerId: 1, Now);
        var line = invoice.AddLine("A-100", quantity: 1, unitPrice: 100m, TaxRate.Standard);
        invoice.AddLine("B-200", quantity: 1, unitPrice: 10m, TaxRate.Exempt);

        invoice.RemoveLine(line);

        Assert.Single(invoice.Lines);
        Assert.Equal(10m, invoice.Total);
    }

    [Fact]
    public void An_invoice_without_lines_cannot_be_issued()
    {
        var invoice = new Invoice(customerId: 1, Now);

        Assert.Throws<DomainException>(invoice.EnsureCanBeIssued);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void A_line_requires_a_positive_quantity(int quantity)
    {
        var invoice = new Invoice(customerId: 1, Now);

        Assert.Throws<DomainException>(() => invoice.AddLine("A-100", quantity, 10m, TaxRate.Standard));
    }

    [Fact]
    public void A_line_cannot_have_a_negative_price()
    {
        var invoice = new Invoice(customerId: 1, Now);

        Assert.Throws<DomainException>(() => invoice.AddLine("A-100", 1, -1m, TaxRate.Standard));
    }

    [Fact]
    public void An_invoice_requires_a_customer()
    {
        Assert.Throws<DomainException>(() => new Invoice(customerId: 0, Now));
    }
}
