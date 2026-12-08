using FluentValidation;
using TechnicalAssesment.Api.DTOs;

namespace TechnicalAssesment.Api.Validators
{
    public class CreatePostRequestValidator : AbstractValidator<CreatePostRequest>
    {
        public CreatePostRequestValidator() {

            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("UserId must be greater than 0.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.");

            RuleFor(x=> x.Body)
                .NotEmpty().WithMessage("Body is required.");

        }
    }
}
