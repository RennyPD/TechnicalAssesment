using FluentValidation;
using TechnicalAssesment.Api.DTOs;
using Microsoft.Extensions.Options;
using TechnicalAssesment.Api.Settings;

namespace TechnicalAssesment.Api.Validators
{
    public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterRequestValidator(IOptions<ValidationSettings>options)
        {
            var settings = options.Value;

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .Matches(settings.EmailPattern)
                .WithMessage("Invalid email format");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(settings.MinimumPasswordLength).WithMessage("Password must be at least 9 characters long.")
                .Matches(settings.UppercasePattern).WithMessage("Password must contain at least one uppercase letter.")
                .Matches(settings.LowercasePattern).WithMessage("Password must contain at least one lowercase letter.")
                .Matches(settings.SpecialCharacterPattern)
                .WithMessage("Password must contain a special character.");
        }
    }
}
