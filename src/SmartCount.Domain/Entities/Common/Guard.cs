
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
}
