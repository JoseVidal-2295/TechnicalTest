using CustomerManagement.Application.Abstractions;
using CustomerManagement.Application.Common;
using CustomerManagement.Domain.Customers;

namespace CustomerManagement.Application.Customers;

public sealed class CustomerService
{
    private readonly ICustomerRepository _customers;
    private readonly ICustomerTypeRepository _customerTypes;

    public CustomerService(ICustomerRepository customers, ICustomerTypeRepository customerTypes)
    {
        _customers = customers;
        _customerTypes = customerTypes;
    }

    public Task<IReadOnlyList<Customer>> GetAllAsync(bool activeOnly = false, CancellationToken cancellationToken = default) =>
        _customers.ListAsync(activeOnly, cancellationToken);

    public async Task<Customer> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await _customers.GetByIdAsync(id, cancellationToken)
        ?? throw new NotFoundException(nameof(Customer), id);

    public async Task<int> CreateAsync(CustomerInput input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var customer = new Customer(input.Name, input.Address, input.CustomerTypeId, input.IsActive);
        await EnsureCustomerTypeExistsAsync(customer.CustomerTypeId, cancellationToken);

        await _customers.AddAsync(customer, cancellationToken);

        return customer.Id;
    }

    public async Task UpdateAsync(int id, CustomerInput input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var customer = await GetByIdAsync(id, cancellationToken);
        customer.UpdateDetails(input.Name, input.Address, input.CustomerTypeId);

        if (input.IsActive)
        {
            customer.Activate();
        }
        else
        {
            customer.Deactivate();
        }

        await EnsureCustomerTypeExistsAsync(customer.CustomerTypeId, cancellationToken);
        await _customers.UpdateAsync(customer, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var customer = await GetByIdAsync(id, cancellationToken);

        if (await _customers.HasInvoicesAsync(id, cancellationToken))
        {
            throw new BusinessRuleException(
                $"'{customer.Name}' has invoices and cannot be deleted. Mark the customer as inactive instead.");
        }

        await _customers.DeleteAsync(customer, cancellationToken);
    }

    private async Task EnsureCustomerTypeExistsAsync(int customerTypeId, CancellationToken cancellationToken)
    {
        if (!await _customerTypes.ExistsAsync(customerTypeId, cancellationToken))
        {
            throw new NotFoundException(nameof(CustomerType), customerTypeId);
        }
    }
}
