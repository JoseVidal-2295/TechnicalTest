using CustomerManagement.Domain.Common;

namespace CustomerManagement.Domain.Customers;

public class CustomerType
{
    public const int DescriptionMaxLength = 70;

    // Required by Entity Framework Core.
    private CustomerType()
    {
    }

    public CustomerType(string description)
    {
        Rename(description);
    }

    public int Id { get; private set; }

    public string Description { get; private set; } = string.Empty;

    public void Rename(string description)
    {
        Description = Guard.RequiredText(description, nameof(Description), DescriptionMaxLength);
    }

    public override string ToString() => Description;
}
