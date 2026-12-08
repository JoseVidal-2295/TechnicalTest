using CustomerManagement.Application.Common;
using CustomerManagement.Application.Customers;
using CustomerManagement.UnitTests.Fakes;

namespace CustomerManagement.UnitTests.Application;

public class CustomerServiceTests
{
    private readonly InMemoryCustomerRepository _customers = new();
    private readonly InMemoryCustomerTypeRepository _customerTypes = new();
    private readonly CustomerService _service;

    public CustomerServiceTests()
    {
        _service = new CustomerService(_customers, _customerTypes);
    }

    [Fact]
    public async Task CreateAsync_stores_a_valid_customer()
    {
        var retail = _customerTypes.Seed("Retail");

        var id = await _service.CreateAsync(new CustomerInput("Jane Doe", "123 Main St", retail.Id, IsActive: true));

        var stored = Assert.Single(_customers.Items);
        Assert.Equal(id, stored.Id);
        Assert.Equal("Jane Doe", stored.Name);
    }

    [Fact]
    public async Task CreateAsync_requires_an_existing_customer_type()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.CreateAsync(new CustomerInput("Jane Doe", null, CustomerTypeId: 99, IsActive: true)));
    }

    [Fact]
    public async Task UpdateAsync_changes_details_and_status()
    {
        var retail = _customerTypes.Seed("Retail");
        var wholesale = _customerTypes.Seed("Wholesale");
        var customer = _customers.Seed("Jane Doe", retail.Id);

        await _service.UpdateAsync(customer.Id, new CustomerInput("Jane Smith", "456 Oak Ave", wholesale.Id, IsActive: false));

        Assert.Equal("Jane Smith", customer.Name);
        Assert.Equal(wholesale.Id, customer.CustomerTypeId);
        Assert.False(customer.IsActive);
    }

    [Fact]
    public async Task DeleteAsync_rejects_customers_with_invoices()
    {
        var retail = _customerTypes.Seed("Retail");
        var customer = _customers.Seed("Jane Doe", retail.Id);
        _customers.CustomersWithInvoices.Add(customer.Id);

        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.DeleteAsync(customer.Id));
        Assert.Single(_customers.Items);
    }
}
