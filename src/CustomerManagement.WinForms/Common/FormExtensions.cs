using CustomerManagement.Application.Common;
using CustomerManagement.Domain.Common;
using Microsoft.Extensions.Logging;

namespace CustomerManagement.WinForms.Common;

internal static class FormExtensions
{
    /// <summary>
    /// Runs a UI operation, showing validation and business errors to the user and
    /// logging anything unexpected. Intended to be awaited from async event handlers.
    /// </summary>
    public static async Task RunSafelyAsync(this Form form, ILogger logger, Func<Task> operation)
    {
        form.UseWaitCursor = true;

        try
        {
            await operation();
        }
        catch (Exception exception) when (exception is DomainException or BusinessRuleException or NotFoundException)
        {
            Dialogs.ShowWarning(form, exception.Message);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unexpected error in {Form}", form.Name);
            Dialogs.ShowError(form, "An unexpected error occurred. The details were written to the application log.");
        }
        finally
        {
            form.UseWaitCursor = false;
        }
    }
}
