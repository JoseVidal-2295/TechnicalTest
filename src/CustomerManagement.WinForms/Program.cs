using CustomerManagement.Application;
using CustomerManagement.Infrastructure;
using CustomerManagement.WinForms.Common;
using CustomerManagement.WinForms.Forms;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CustomerManagement.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        using var host = CreateHost();
        var logger = host.Services.GetRequiredService<ILogger<MainForm>>();

        System.Windows.Forms.Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        System.Windows.Forms.Application.ThreadException += (_, args) =>
        {
            logger.LogError(args.Exception, "Unhandled UI exception");
            Dialogs.ShowError(null, "An unexpected error occurred. The details were written to the application log.");
        };

        System.Windows.Forms.Application.Run(host.Services.GetRequiredService<MainForm>());
    }

    private static IHost CreateHost() =>
        Host.CreateDefaultBuilder()
            .UseContentRoot(AppContext.BaseDirectory)
            .ConfigureServices((context, services) =>
            {
                var connectionString = context.Configuration.GetConnectionString("CustomerManagement")
                    ?? throw new InvalidOperationException("Connection string 'CustomerManagement' is not configured.");

                services
                    .AddApplication()
                    .AddInfrastructure(connectionString)
                    .AddWindowsForms();
            })
            .Build();
}
