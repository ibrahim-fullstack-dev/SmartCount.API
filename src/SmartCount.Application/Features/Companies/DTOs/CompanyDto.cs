namespace SmartCount.Application.Features.Companies.DTOs;

public class CompanyDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int DefaultCurrencyId { get; set; }

    public string? Address { get; set; }

    public string? RegistrationNumber { get; set; }

    public string? TaxNumber { get; set; }

    public bool IsActive { get; set; }
}