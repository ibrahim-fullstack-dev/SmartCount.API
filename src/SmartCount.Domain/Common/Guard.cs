
using System.Net.Mail;

namespace SmartCount.Domain.Common;

public static class Guard
{
    public static void AgainstInvalidId(int id, string parameterName)
    {
        if (id <= 0)
            throw new ArgumentException(
                $"Invalid {parameterName}.");
    }

    public static void AgainstNullOrWhiteSpace(string? value,string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(
                $"{parameterName} is required.");
    }

    public static void AgainstMaxLength(string value,int maxLength,string parameterName)
    {
        if (value.Trim().Length > maxLength)
            throw new ArgumentException(
                $"{parameterName} cannot exceed {maxLength} characters.");
    }

    public static void AgainstNegativeNumber(decimal value, string parameterName)
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException(
                parameterName,
                $"{parameterName} cannot be negative.");
    }

    public static void AgainstPositiveNumber(decimal value, string parameterName)
    {
        if (value <= 0)
            throw new ArgumentOutOfRangeException(
                parameterName,
                $"{parameterName} must be positive.");
    }

    public static void AgainstZero(decimal value, string parameterName)
    {
        if (value == 0)
            throw new ArgumentOutOfRangeException(
                parameterName,
                $"{parameterName} cannot be zero.");
    }

    public static void AgainstDefaultDate(DateTime date, string parameterName)
    {
        if (date == default)
            throw new ArgumentException(
                $"{parameterName} is required.",
                parameterName);
    }

    public static void AgainstInvalidDateRange(DateTime startDate,DateTime endDate,string startParameterName,string endParameterName)
    {
        AgainstDefaultDate(startDate, startParameterName);
        AgainstDefaultDate(endDate, endParameterName);

        if (endDate.Date < startDate.Date)
            throw new ArgumentException(
                $"{endParameterName} cannot be earlier than {startParameterName}.",
                endParameterName);
    }

    public static void AgainstInvalidEmail(string? email, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(email))
            return;

        if (!MailAddress.TryCreate(email.Trim(), out _))
            throw new ArgumentException(
                $"Invalid {parameterName}.", parameterName);
    }

    public static string ValidateRequiredText(string? value,int maxLength,string parameterName)
    {
        AgainstNullOrWhiteSpace(value, parameterName);

        value = value!.Trim();

        AgainstMaxLength(value, maxLength, parameterName);

        return value;
    }

    public static string? ValidateOptionalText(string? value,int maxLength,string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        value = value.Trim();

        AgainstMaxLength(value, maxLength, parameterName);

        return value;
    }

    public static void AgainstOutOfRange(decimal value,decimal minValue,decimal maxValue,string parameterName)
    {
        if (minValue > maxValue)
            throw new ArgumentException(
                "Minimum value cannot be greater than maximum value.");

        if (value < minValue || value > maxValue)
            throw new ArgumentOutOfRangeException(
                parameterName,
                $"{parameterName} must be between {minValue} and {maxValue}.");
    }

    public static void AgainstOutOfRange(int value, int minValue, int maxValue, string parameterName)
    {
        if (minValue > maxValue)
            throw new ArgumentException(
                "Minimum value cannot be greater than maximum value.");

        if (value < minValue || value > maxValue)
            throw new ArgumentOutOfRangeException(
                parameterName,
                $"{parameterName} must be between {minValue} and {maxValue}.");
    }

    public static string ValidateCode(string? value,int maxLength,string parameterName, bool allowDot = false)
    {
        AgainstNullOrWhiteSpace(value, parameterName);

        value = value!.Trim().ToUpperInvariant();

        AgainstMaxLength(value, maxLength, parameterName);

        bool isValid = allowDot? value.Split('.').All(segment => segment.Length > 0 && segment.All(c => char.IsAsciiLetterOrDigit(c) || c == '_')): value.All(c => char.IsAsciiLetterOrDigit(c) || c == '_');

        if (!isValid)
        {
            throw new ArgumentException($"{parameterName} contains invalid characters.", parameterName);
        }

        return value;
    }
}
