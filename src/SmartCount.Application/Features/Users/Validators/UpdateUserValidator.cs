using FluentValidation;
using SmartCount.Application.Features.Users.DTOs;

namespace SmartCount.Application.Features.Users.Validators;

public class UpdateUserValidator : AbstractValidator<UpdateUserDto>
{
    public UpdateUserValidator()
    {
        RuleFor(x => x.UserName).NotEmpty().MaximumLength(256);

        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);

        RuleFor(x => x.PhoneNumber).MaximumLength(20);
    }
}