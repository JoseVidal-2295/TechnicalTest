using CustomerManagement.Domain.Common;

namespace CustomerManagement.Domain.Customers;

public class Customer
{
    public const int NameMaxLength = 70;
    public const int AddressMaxLength = 120;

    // Required by Entity Framework Core.
    private Customer()
    {
    }

    public Customer(string name, string? address, int customerTypeId, bool isActive = true)
    {
        UpdateDetails(name, address, customerTypeId);
        IsActive = isActive;
    }

    public int Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Address { get; private set; } = string.Empty;

    public bool IsActive { get; private set; }

    public int CustomerTypeId { get; private set; }

    public CustomerType? CustomerType { get; private set; }

    public void UpdateDetails(string name, string? address, int customerTypeId)
    {
        Name = Guard.RequiredText(name, nameof(Name), NameMaxLength);
        Address = Guard.OptionalText(address, nameof(Address), AddressMaxLength);
        CustomerTypeId = Guard.PositiveId(customerTypeId, "Customer type");
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    public override string ToString() => Name;
}
