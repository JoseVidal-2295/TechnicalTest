using CustomerManagement.Domain.Common;
using CustomerManagement.Domain.Customers;

namespace CustomerManagement.UnitTests.Domain;

public class CustomerTests
{
    [Fact]
    public void Text_fields_are_trimmed()
    {
        var customer = new Customer("  Jane Doe  ", "  123 Main St  ", customerTypeId: 1);

        Assert.Equal("Jane Doe", customer.Name);
        Assert.Equal("123 Main St", customer.Address);
    }

    [Fact]
    public void Address_is_optional()
    {
        var customer = new Customer("Jane Doe", address: null, customerTypeId: 1);

        Assert.Equal(string.Empty, customer.Address);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Name_is_required(string name)
    {
        Assert.Throws<DomainException>(() => new Customer(name, null, customerTypeId: 1));
    }

    [Fact]
    public void Name_cannot_exceed_the_column_length()
    {
        var name = new string('x', Customer.NameMaxLength + 1);

        Assert.Throws<DomainException>(() => new Customer(name, null, customerTypeId: 1));
    }

    [Fact]
    public void Customer_type_is_required()
    {
        Assert.Throws<DomainException>(() => new Customer("Jane Doe", null, customerTypeId: 0));
    }

    [Fact]
    public void Customers_can_be_deactivated_and_reactivated()
    {
        var customer = new Customer("Jane Doe", null, customerTypeId: 1);

        customer.Deactivate();
        Assert.False(customer.IsActive);

        customer.Activate();
        Assert.True(customer.IsActive);
    }
}
