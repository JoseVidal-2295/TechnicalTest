using CustomerManagement.Domain.Invoicing;

namespace CustomerManagement.Application.Invoicing;

public sealed record InvoiceLineInput(string ItemCode, int Quantity, decimal UnitPrice, TaxRate TaxRate);
