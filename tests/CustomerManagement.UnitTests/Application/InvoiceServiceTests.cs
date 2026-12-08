using CustomerManagement.Application.Common;
using CustomerManagement.Application.Invoicing;
using CustomerManagement.Domain.Common;
using CustomerManagement.Domain.Invoicing;
using CustomerManagement.UnitTests.Fakes;

namespace CustomerManagement.UnitTests.Application;

public class InvoiceServiceTests
{
    private static readonly DateTime Now = new(2026, 1, 15, 12, 0, 0, DateTimeKind.Utc);

    private readonly InMemoryInvoiceRepository _invoices = new();
    private readonly InMemoryCustomerRepository _customers = new();
    private readonly InvoiceService _service;

    public InvoiceServiceTests()
    {
        _service = new InvoiceService(_invoices, _customers, new FixedClock(Now));
    }

    [Fact]
    public async Task CreateAsync_stores_the_invoice_with_calculated_totals()
    {
        var customer = _customers.Seed("Jane Doe", customerTypeId: 1);
        InvoiceLineInput[] lines =
        [
            new("A-100", 2, 50m, TaxRate.Standard),
            new("B-200", 1, 100m, TaxRate.Reduced),
        ];

        var id = await _service.CreateAsync(customer.Id, lines);

        var invoice = Assert.Single(_invoices.Items);
        Assert.Equal(id, invoice.Id);
        Assert.Equal(Now, invoice.CreatedAtUtc);
        Assert.Equal(200m, invoice.SubTotal);
        Assert.Equal(34m, invoice.TaxTotal);
        Assert.Equal(234m, invoice.Total);
    }

    [Fact]
    public async Task CreateAsync_requires_at_least_one_line()
    {
        var customer = _customers.Seed("Jane Doe", customerTypeId: 1);

        await Assert.ThrowsAsync<DomainException>(() => _service.CreateAsync(customer.Id, []));
        Assert.Empty(_invoices.Items);
    }

    [Fact]
    public async Task CreateAsync_rejects_inactive_customers()
    {
        var customer = _customers.Seed("Jane Doe", customerTypeId: 1, isActive: false);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _service.CreateAsync(customer.Id, [new InvoiceLineInput("A-100", 1, 10m, TaxRate.Exempt)]));
    }

    [Fact]
    public async Task CreateAsync_rejects_unknown_customers()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.CreateAsync(99, [new InvoiceLineInput("A-100", 1, 10m, TaxRate.Exempt)]));
    }
}
