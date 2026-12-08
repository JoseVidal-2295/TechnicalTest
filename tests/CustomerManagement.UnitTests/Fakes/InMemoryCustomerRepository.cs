using CustomerManagement.Application.Abstractions;
using CustomerManagement.Domain.Customers;

namespace CustomerManagement.UnitTests.Fakes;

internal sealed class InMemoryCustomerRepository : ICustomerRepository
{
    private readonly List<Customer> _items = [];
    private int _nextId = 1;

    public HashSet<int> CustomersWithInvoices { get; } = [];

    public IReadOnlyList<Customer> Items => _items;

    public Customer Seed(string name, int customerTypeId, bool isActive = true)
    {
        var customer = new Customer(name, address: null, customerTypeId, isActive);
        EntityId.Assign(customer, _nextId++);
        _items.Add(customer);

        return customer;
    }

    public Task<IReadOnlyList<Customer>> ListAsync(bool activeOnly = false, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Customer>>(_items.Where(item => !activeOnly || item.IsActive).ToList());

    public Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.SingleOrDefault(item => item.Id == id));

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.Any(item => item.Id == id));

    public Task<bool> HasInvoicesAsync(int id, CancellationToken cancellationToken = default) =>
        Task.FromResult(CustomersWithInvoices.Contains(id));

    public Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        EntityId.Assign(customer, _nextId++);
        _items.Add(customer);

        return Task.CompletedTask;
    }

    public Task UpdateAsync(Customer customer, CancellationToken cancellationToken = default) => Task.CompletedTask;

    public Task DeleteAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        _items.Remove(customer);

        return Task.CompletedTask;
    }
}
