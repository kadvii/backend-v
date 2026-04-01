using eVisaPlatform.Application.DTOs.Auth;
using eVisaPlatform.Application.DTOs.User;
using eVisaPlatform.Application.DTOs.Visa;
using FluentValidation;

namespace eVisaPlatform.Application.Validators;

public class LoginValidator : AbstractValidator<LoginDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
    }
}

public class CreateUserValidator : AbstractValidator<CreateUserDto>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6)
            .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches(@"[0-9]").WithMessage("Password must contain at least one digit.");
        RuleFor(x => x.Role).IsInEnum();
    }
}

public class CreateVisaApplicationValidator : AbstractValidator<CreateVisaApplicationDto>
{
    public CreateVisaApplicationValidator()
    {
        RuleFor(x => x.VisaType).IsInEnum();
    }
}

public class UpdateVisaApplicationValidator : AbstractValidator<UpdateVisaApplicationDto>
{
    public UpdateVisaApplicationValidator()
    {
        RuleFor(x => x.VisaType).IsInEnum().When(x => x.VisaType.HasValue);
    }
}
