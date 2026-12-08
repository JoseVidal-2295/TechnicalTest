using CustomerManagement.Domain.Common;
using CustomerManagement.Domain.Customers;

namespace CustomerManagement.Domain.Invoicing;

public class Invoice
{
    private readonly List<InvoiceLine> _lines = [];

    // Required by Entity Framework Core.
    private Invoice()
    {
    }

    public Invoice(int customerId, DateTime createdAtUtc)
    {
        if (customerId <= 0)
        {
            throw new DomainException("A customer must be selected.");
        }

        CustomerId = customerId;
        CreatedAtUtc = createdAtUtc;
    }

    public int Id { get; private set; }

    public int CustomerId { get; private set; }

    public Customer? Customer { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public decimal SubTotal { get; private set; }

    public decimal TaxTotal { get; private set; }

    public decimal Total { get; private set; }

    public IReadOnlyCollection<InvoiceLine> Lines => _lines.AsReadOnly();

    public InvoiceLine AddLine(string itemCode, int quantity, decimal unitPrice, TaxRate taxRate)
    {
        var line = new InvoiceLine(itemCode, quantity, unitPrice, taxRate);
        _lines.Add(line);
        RecalculateTotals();

        return line;
    }

    public void RemoveLine(InvoiceLine line)
    {
        if (!_lines.Remove(line))
        {
            throw new DomainException("The line does not belong to this invoice.");
        }

        RecalculateTotals();
    }

    /// <summary>
    /// Verifies that the invoice can be persisted.
    /// </summary>
    public void EnsureCanBeIssued()
    {
        if (_lines.Count == 0)
        {
            throw new DomainException("An invoice must contain at least one line.");
        }
    }

    private void RecalculateTotals()
    {
        SubTotal = _lines.Sum(line => line.SubTotal);
        TaxTotal = _lines.Sum(line => line.TaxAmount);
        Total = _lines.Sum(line => line.Total);
    }
}
