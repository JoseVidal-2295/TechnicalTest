using CustomerManagement.Application.Abstractions;
using CustomerManagement.Domain.Customers;

namespace CustomerManagement.UnitTests.Fakes;

internal sealed class InMemoryCustomerTypeRepository : ICustomerTypeRepository
{
    private readonly List<CustomerType> _items = [];
    private int _nextId = 1;

    public HashSet<int> TypesInUse { get; } = [];

    public IReadOnlyList<CustomerType> Items => _items;

    public CustomerType Seed(string description)
    {
        var customerType = new CustomerType(description);
        EntityId.Assign(customerType, _nextId++);
        _items.Add(customerType);

        return customerType;
    }

    public Task<IReadOnlyList<CustomerType>> ListAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<CustomerType>>(_items.ToList());

    public Task<CustomerType?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.SingleOrDefault(item => item.Id == id));

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.Any(item => item.Id == id));

    public Task<bool> DescriptionExistsAsync(string description, int? excludingId = null, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.Any(item =>
            string.Equals(item.Description, description, StringComparison.OrdinalIgnoreCase)
            && item.Id != excludingId));

    public Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken = default) =>
        Task.FromResult(TypesInUse.Contains(id));

    public Task AddAsync(CustomerType customerType, CancellationToken cancellationToken = default)
    {
        EntityId.Assign(customerType, _nextId++);
        _items.Add(customerType);

        return Task.CompletedTask;
    }

    public Task UpdateAsync(CustomerType customerType, CancellationToken cancellationToken = default) => Task.CompletedTask;

    public Task DeleteAsync(CustomerType customerType, CancellationToken cancellationToken = default)
    {
        _items.Remove(customerType);

        return Task.CompletedTask;
    }
}
