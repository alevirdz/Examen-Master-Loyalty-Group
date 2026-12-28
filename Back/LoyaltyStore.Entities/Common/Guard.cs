namespace LoyaltyStore.Entities.Common;

internal static class Guard
{
    public static string RequireText(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException($"{fieldName} is required");
        }

        return value.Trim();
    }

    public static decimal RequirePositive(decimal value, string fieldName)
    {
        if (value <= 0)
        {
            throw new DomainException($"{fieldName} must be greater than zero");
        }

        return value;
    }

    public static int RequirePositive(int value, string fieldName)
    {
        if (value <= 0)
        {
            throw new DomainException($"{fieldName} must be greater than zero");
        }

        return value;
    }

    public static int RequireNonNegative(int value, string fieldName)
    {
        if (value < 0)
        {
            throw new DomainException($"{fieldName} cannot be negative");
        }

        return value;
    }
}
