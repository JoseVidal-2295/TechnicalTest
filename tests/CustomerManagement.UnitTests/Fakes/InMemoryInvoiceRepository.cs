using CustomerManagement.Application.Abstractions;
using CustomerManagement.Domain.Invoicing;

namespace CustomerManagement.UnitTests.Fakes;

internal sealed class InMemoryInvoiceRepository : IInvoiceRepository
{
    private readonly List<Invoice> _items = [];
    private int _nextId = 1;

    public IReadOnlyList<Invoice> Items => _items;

    public Task<IReadOnlyList<Invoice>> ListAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Invoice>>(_items.ToList());

    public Task<Invoice?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.SingleOrDefault(item => item.Id == id));

    public Task AddAsync(Invoice invoice, CancellationToken cancellationToken = default)
    {
        EntityId.Assign(invoice, _nextId++);
        _items.Add(invoice);

        return Task.CompletedTask;
    }

    public Task DeleteAsync(Invoice invoice, CancellationToken cancellationToken = default)
    {
        _items.Remove(invoice);

        return Task.CompletedTask;
    }
}
