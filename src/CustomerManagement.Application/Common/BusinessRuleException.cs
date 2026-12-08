namespace CustomerManagement.Application.Common;

/// <summary>
/// Raised when a request is valid on its own but conflicts with the current data,
/// for example deleting a record that is still referenced.
/// </summary>
public sealed class BusinessRuleException : Exception
{
    public BusinessRuleException(string message)
        : base(message)
    {
    }
}
