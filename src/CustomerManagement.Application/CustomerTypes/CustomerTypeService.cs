using CustomerManagement.Application.Abstractions;
using CustomerManagement.Application.Common;
using CustomerManagement.Domain.Customers;

namespace CustomerManagement.Application.CustomerTypes;

public sealed class CustomerTypeService
{
    private readonly ICustomerTypeRepository _repository;

    public CustomerTypeService(ICustomerTypeRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<CustomerType>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _repository.ListAsync(cancellationToken);

    public async Task<CustomerType> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await _repository.GetByIdAsync(id, cancellationToken)
        ?? throw new NotFoundException(nameof(CustomerType), id);

    public async Task<int> CreateAsync(string description, CancellationToken cancellationToken = default)
    {
        var customerType = new CustomerType(description);
        await EnsureDescriptionIsUniqueAsync(customerType.Description, excludingId: null, cancellationToken);

        await _repository.AddAsync(customerType, cancellationToken);

        return customerType.Id;
    }

    public async Task UpdateAsync(int id, string description, CancellationToken cancellationToken = default)
    {
        var customerType = await GetByIdAsync(id, cancellationToken);
        customerType.Rename(description);
        await EnsureDescriptionIsUniqueAsync(customerType.Description, id, cancellationToken);

        await _repository.UpdateAsync(customerType, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var customerType = await GetByIdAsync(id, cancellationToken);

        if (await _repository.IsInUseAsync(id, cancellationToken))
        {
            throw new BusinessRuleException(
                $"The customer type '{customerType.Description}' cannot be deleted because it is assigned to one or more customers.");
        }

        await _repository.DeleteAsync(customerType, cancellationToken);
    }

    private async Task EnsureDescriptionIsUniqueAsync(string description, int? excludingId, CancellationToken cancellationToken)
    {
        if (await _repository.DescriptionExistsAsync(description, excludingId, cancellationToken))
        {
            throw new BusinessRuleException($"A customer type named '{description}' already exists.");
        }
    }
}
