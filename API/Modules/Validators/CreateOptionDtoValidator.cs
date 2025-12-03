using Api.Dtos;
using API.Dtos;
using FluentValidation;

namespace API.Modules.Validators
{
    public class CreateOptionDtoValidator : AbstractValidator<CreateOptionDto>
    {
        public CreateOptionDtoValidator() 
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MinimumLength(3)
                .WithMessage("Option name is required.")
                .MaximumLength(100)
                .WithMessage("Name must be at most 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(300)
                .WithMessage("Description must be at most 300 characters.");
        }
    }
}
