using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Entities.Options.Commands
{
    public class CreateOptionCommandValidator : AbstractValidator<CreateOptionCommand>
    {
        public CreateOptionCommandValidator() 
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
