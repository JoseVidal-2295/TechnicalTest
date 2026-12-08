using System.ComponentModel;
using CustomerManagement.Domain.Customers;

namespace CustomerManagement.WinForms.Rows;

internal sealed class CustomerRow
{
    [DisplayName("Customer ID")]
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Address { get; init; } = string.Empty;

    [DisplayName("Customer type")]
    public string CustomerType { get; init; } = string.Empty;

    [DisplayName("Active")]
    public bool IsActive { get; init; }

    [Browsable(false)]
    public int CustomerTypeId { get; init; }

    public static CustomerRow From(Customer customer) => new()
    {
        Id = customer.Id,
        Name = customer.Name,
        Address = customer.Address,
        CustomerType = customer.CustomerType?.Description ?? string.Empty,
        IsActive = customer.IsActive,
        CustomerTypeId = customer.CustomerTypeId,
    };
}
