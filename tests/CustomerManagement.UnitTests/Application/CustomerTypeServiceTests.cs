using CustomerManagement.Application.Common;
using CustomerManagement.Application.CustomerTypes;
using CustomerManagement.UnitTests.Fakes;

namespace CustomerManagement.UnitTests.Application;

public class CustomerTypeServiceTests
{
    private readonly InMemoryCustomerTypeRepository _repository = new();
    private readonly CustomerTypeService _service;

    public CustomerTypeServiceTests()
    {
        _service = new CustomerTypeService(_repository);
    }

    [Fact]
    public async Task CreateAsync_stores_the_customer_type()
    {
        var id = await _service.CreateAsync("Retail");

        var stored = Assert.Single(_repository.Items);
        Assert.Equal(id, stored.Id);
        Assert.Equal("Retail", stored.Description);
    }

    [Fact]
    public async Task CreateAsync_rejects_duplicate_descriptions()
    {
        _repository.Seed("Retail");

        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.CreateAsync("retail"));
    }

    [Fact]
    public async Task UpdateAsync_allows_keeping_the_same_description()
    {
        var existing = _repository.Seed("Retail");

        await _service.UpdateAsync(existing.Id, "Retail");

        Assert.Equal("Retail", existing.Description);
    }

    [Fact]
    public async Task DeleteAsync_rejects_types_assigned_to_customers()
    {
        var existing = _repository.Seed("Retail");
        _repository.TypesInUse.Add(existing.Id);

        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.DeleteAsync(existing.Id));
        Assert.Single(_repository.Items);
    }

    [Fact]
    public async Task GetByIdAsync_throws_when_the_type_does_not_exist()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(42));
    }
}
