namespace SmartCount.Application.Features.Companies.DTOs;

public class CreateCompanyDto
{
    public string Name { get; set; } = string.Empty;

    public int DefaultCurrencyId { get; set; }

    public string? Address { get; set; }

    public string? RegistrationNumber { get; set; }

    public string? TaxNumber { get; set; }
}