using CustomerManagement.Domain.Customers;

namespace CustomerManagement.Application.Abstractions;

public interface ICustomerRepository
{
    Task<IReadOnlyList<Customer>> ListAsync(bool activeOnly = false, CancellationToken cancellationToken = default);

    Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> HasInvoicesAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(Customer customer, CancellationToken cancellationToken = default);

    Task UpdateAsync(Customer customer, CancellationToken cancellationToken = default);

    Task DeleteAsync(Customer customer, CancellationToken cancellationToken = default);
}
