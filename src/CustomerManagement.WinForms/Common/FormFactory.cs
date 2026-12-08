using Microsoft.Extensions.DependencyInjection;

namespace CustomerManagement.WinForms.Common;

/// <summary>
/// Creates child forms with their dependencies resolved from the container.
/// </summary>
/// <remarks>
/// Forms are created with <see cref="ActivatorUtilities"/> instead of being registered as
/// transient services, so the root container does not keep a reference to every closed
/// form until the application exits.
/// </remarks>
internal sealed class FormFactory : IFormFactory
{
    private readonly IServiceProvider _serviceProvider;

    public FormFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public TForm Create<TForm>()
        where TForm : Form =>
        ActivatorUtilities.CreateInstance<TForm>(_serviceProvider);
}
