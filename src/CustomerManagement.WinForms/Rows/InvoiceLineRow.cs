using System.ComponentModel;
using CustomerManagement.Domain.Invoicing;

namespace CustomerManagement.WinForms.Rows;

internal sealed class InvoiceLineRow
{
    [DisplayName("Item code")]
    public string ItemCode { get; init; } = string.Empty;

    public int Quantity { get; init; }

    [DisplayName("Unit price")]
    public decimal UnitPrice { get; init; }

    [DisplayName("Tax %")]
    public decimal TaxPercentage { get; init; }

    public decimal SubTotal { get; init; }

    [DisplayName("Tax")]
    public decimal TaxAmount { get; init; }

    public decimal Total { get; init; }

    public static InvoiceLineRow From(InvoiceLine line) => new()
    {
        ItemCode = line.ItemCode,
        Quantity = line.Quantity,
        UnitPrice = line.UnitPrice,
        TaxPercentage = line.TaxPercentage,
        SubTotal = line.SubTotal,
        TaxAmount = line.TaxAmount,
        Total = line.Total,
    };
}
