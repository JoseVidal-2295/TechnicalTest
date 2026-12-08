using CustomerManagement.Domain.Customers;

namespace CustomerManagement.Application.Abstractions;

public interface ICustomerTypeRepository
{
    Task<IReadOnlyList<CustomerType>> ListAsync(CancellationToken cancellationToken = default);

    Task<CustomerType?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> DescriptionExistsAsync(string description, int? excludingId = null, CancellationToken cancellationToken = default);

    Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(CustomerType customerType, CancellationToken cancellationToken = default);

    Task UpdateAsync(CustomerType customerType, CancellationToken cancellationToken = default);

    Task DeleteAsync(CustomerType customerType, CancellationToken cancellationToken = default);
}
