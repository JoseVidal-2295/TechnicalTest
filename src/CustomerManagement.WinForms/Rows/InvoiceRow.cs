using System.ComponentModel;
using CustomerManagement.Domain.Invoicing;

namespace CustomerManagement.WinForms.Rows;

internal sealed class InvoiceRow
{
    [DisplayName("Invoice ID")]
    public int Id { get; init; }

    [DisplayName("Date")]
    public DateTime CreatedAt { get; init; }

    public string Customer { get; init; } = string.Empty;

    public decimal SubTotal { get; init; }

    [DisplayName("Tax")]
    public decimal TaxTotal { get; init; }

    public decimal Total { get; init; }

    public static InvoiceRow From(Invoice invoice) => new()
    {
        Id = invoice.Id,
        CreatedAt = invoice.CreatedAtUtc.ToLocalTime(),
        Customer = invoice.Customer?.Name ?? $"#{invoice.CustomerId}",
        SubTotal = invoice.SubTotal,
        TaxTotal = invoice.TaxTotal,
        Total = invoice.Total,
    };
}
