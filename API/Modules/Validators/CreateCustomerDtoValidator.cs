using Api.Dtos;
using API.Dtos;
using FluentValidation;

namespace API.Modules.Validators
{
    public class CreateCustomerDtoValidator : AbstractValidator<CreateCustomerDto>
    {
        public CreateCustomerDtoValidator() 
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MinimumLength(3)
                .WithMessage("Name is required.")
                .MaximumLength(100)
                .WithMessage("Name must be at most 100 characters.");

            RuleFor(x => x.Email)
                .MinimumLength(5)
                .MaximumLength(100)
                .WithMessage("Email is not valid.");

            RuleFor(x => x.Phone)
                .Matches(@"^[0-9+\-\s()]+$")
                .MinimumLength(5)
                .MaximumLength(11)
                .WithMessage("Phone contains invalid characters.");

            RuleFor(x => x.Notes)
                .MaximumLength(500)
                .WithMessage("Notes must be at most 500 characters.");
        }
    }
}
