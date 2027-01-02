namespace SmartCount.Application.Features.Companies.DTOs;

public class UpdateCompanyDto
{
    public string Name { get; set; } = string.Empty;

    public string? Address { get; set; }

    public string? RegistrationNumber { get; set; }

    public string? TaxNumber { get; set; }
}