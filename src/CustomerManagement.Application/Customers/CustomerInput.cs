namespace CustomerManagement.Application.Customers;

public sealed record CustomerInput(string Name, string? Address, int CustomerTypeId, bool IsActive);
