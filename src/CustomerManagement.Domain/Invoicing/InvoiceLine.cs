using CustomerManagement.Domain.Common;

namespace CustomerManagement.Domain.Invoicing;

public class InvoiceLine
{
    public const int ItemCodeMaxLength = 20;

    // Required by Entity Framework Core.
    private InvoiceLine()
    {
    }

    internal InvoiceLine(string itemCode, int quantity, decimal unitPrice, TaxRate taxRate)
    {
        ArgumentNullException.ThrowIfNull(taxRate);

        if (quantity <= 0)
        {
            throw new DomainException("Quantity must be greater than zero.");
        }

        if (unitPrice < 0)
        {
            throw new DomainException("Unit price cannot be negative.");
        }

        ItemCode = Guard.RequiredText(itemCode, "Item code", ItemCodeMaxLength);
        Quantity = quantity;
        UnitPrice = Math.Round(unitPrice, 2, MidpointRounding.AwayFromZero);
        TaxPercentage = taxRate.Percentage;
        SubTotal = Math.Round(Quantity * UnitPrice, 2, MidpointRounding.AwayFromZero);
        TaxAmount = taxRate.CalculateTax(SubTotal);
        Total = SubTotal + TaxAmount;
    }

    public int Id { get; private set; }

    public int InvoiceId { get; private set; }

    public string ItemCode { get; private set; } = string.Empty;

    public int Quantity { get; private set; }

    public decimal UnitPrice { get; private set; }

    public decimal TaxPercentage { get; private set; }

    public decimal SubTotal { get; private set; }

    public decimal TaxAmount { get; private set; }

    public decimal Total { get; private set; }
}
