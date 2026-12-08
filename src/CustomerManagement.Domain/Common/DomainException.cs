namespace CustomerManagement.Domain.Common;

/// <summary>
/// Raised when an operation would leave an entity in an invalid state.
/// The message is safe to show to the end user.
/// </summary>
public sealed class DomainException : Exception
{
    public DomainException(string message)
        : base(message)
    {
    }
}
