using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Entities.Options.Commands
{
    public class UpdateOptionCommandValidator : AbstractValidator<UpdateOptionCommand>
    {
        public UpdateOptionCommandValidator()
        {
            RuleFor(x => x.OptionId)
                .NotEmpty()
                .WithMessage("OptionId is required.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Option name is required.")
                .MinimumLength(3)
                .WithMessage("Option name must be at least 3 characters.")
                .MaximumLength(100)
                .WithMessage("Option name must be at most 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(300)
                .WithMessage("Description must be at most 300 characters.");
        }
    }
}
