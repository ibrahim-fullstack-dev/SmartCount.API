using FluentValidation;
using SmartCount.Application.Features.Users.DTOs;

namespace SmartCount.Application.Features.Users.Validators;

public class CreateUserValidator : AbstractValidator<CreateUserDto>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.UserName).NotEmpty().MaximumLength(256);

        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);

        RuleFor(x => x.PhoneNumber).MaximumLength(20);

        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(128);
    }
}