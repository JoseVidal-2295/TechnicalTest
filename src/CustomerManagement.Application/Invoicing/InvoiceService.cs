using CustomerManagement.Application.Abstractions;
using CustomerManagement.Application.Common;
using CustomerManagement.Domain.Customers;
using CustomerManagement.Domain.Invoicing;

namespace CustomerManagement.Application.Invoicing;

public sealed class InvoiceService
{
    private readonly IInvoiceRepository _invoices;
    private readonly ICustomerRepository _customers;
    private readonly IClock _clock;

    public InvoiceService(IInvoiceRepository invoices, ICustomerRepository customers, IClock clock)
    {
        _invoices = invoices;
        _customers = customers;
        _clock = clock;
    }

    public Task<IReadOnlyList<Invoice>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _invoices.ListAsync(cancellationToken);

    public async Task<Invoice> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await _invoices.GetByIdAsync(id, cancellationToken)
        ?? throw new NotFoundException(nameof(Invoice), id);

    public async Task<int> CreateAsync(int customerId, IEnumerable<InvoiceLineInput> lines, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(lines);

        var customer = await _customers.GetByIdAsync(customerId, cancellationToken)
            ?? throw new NotFoundException(nameof(Customer), customerId);

        if (!customer.IsActive)
        {
            throw new BusinessRuleException($"'{customer.Name}' is inactive and cannot be invoiced.");
        }

        var invoice = new Invoice(customer.Id, _clock.UtcNow);

        foreach (var line in lines)
        {
            invoice.AddLine(line.ItemCode, line.Quantity, line.UnitPrice, line.TaxRate);
        }

        invoice.EnsureCanBeIssued();
        await _invoices.AddAsync(invoice, cancellationToken);

        return invoice.Id;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var invoice = await GetByIdAsync(id, cancellationToken);
        await _invoices.DeleteAsync(invoice, cancellationToken);
    }
}
