using System.ComponentModel;
using CustomerManagement.Domain.Customers;

namespace CustomerManagement.WinForms.Rows;

internal sealed class CustomerTypeRow
{
    [DisplayName("Type ID")]
    public int Id { get; init; }

    public string Description { get; init; } = string.Empty;

    public static CustomerTypeRow From(CustomerType customerType) => new()
    {
        Id = customerType.Id,
        Description = customerType.Description,
    };
}
