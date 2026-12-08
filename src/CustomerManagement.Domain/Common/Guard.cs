namespace CustomerManagement.Domain.Common;

internal static class Guard
{
    public static string RequiredText(string? value, string fieldName, int maxLength)
    {
        var trimmed = value?.Trim();

        if (string.IsNullOrEmpty(trimmed))
        {
            throw new DomainException($"{fieldName} is required.");
        }

        if (trimmed.Length > maxLength)
        {
            throw new DomainException($"{fieldName} cannot be longer than {maxLength} characters.");
        }

        return trimmed;
    }

    public static string OptionalText(string? value, string fieldName, int maxLength)
    {
        var trimmed = value?.Trim() ?? string.Empty;

        if (trimmed.Length > maxLength)
        {
            throw new DomainException($"{fieldName} cannot be longer than {maxLength} characters.");
        }

        return trimmed;
    }

    public static int PositiveId(int value, string fieldName)
    {
        if (value <= 0)
        {
            throw new DomainException($"{fieldName} must be selected.");
        }

        return value;
    }
}
