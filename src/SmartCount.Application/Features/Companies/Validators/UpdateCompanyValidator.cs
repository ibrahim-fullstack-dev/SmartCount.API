using FluentValidation;
using SmartCount.Application.Features.Companies.DTOs;

namespace SmartCount.Application.Features.Companies.Validators;

public class UpdateCompanyValidator : AbstractValidator<UpdateCompanyDto>
{
    public UpdateCompanyValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(80);

        RuleFor(x => x.Address).MaximumLength(250);

        RuleFor(x => x.RegistrationNumber).MaximumLength(36);

        RuleFor(x => x.TaxNumber).MaximumLength(36);
    }
}