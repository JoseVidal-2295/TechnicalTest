using CustomerManagement.WinForms.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace CustomerManagement.WinForms.Common;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddWindowsForms(this IServiceCollection services)
    {
        services.AddSingleton<IFormFactory, FormFactory>();
        services.AddSingleton<MainForm>();

        return services;
    }
}
