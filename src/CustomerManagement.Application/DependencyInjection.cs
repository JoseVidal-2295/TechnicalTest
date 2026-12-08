using CustomerManagement.Application.Customers;
using CustomerManagement.Application.CustomerTypes;
using CustomerManagement.Application.Invoicing;
using Microsoft.Extensions.DependencyInjection;

namespace CustomerManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddTransient<CustomerTypeService>();
        services.AddTransient<CustomerService>();
        services.AddTransient<InvoiceService>();

        return services;
    }
}
