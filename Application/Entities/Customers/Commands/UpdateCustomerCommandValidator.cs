using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Entities.Customers.Commands
{
    public class UpdateCustomerCommandValidator : AbstractValidator<UpdateCustomerCommand>
    {
        public UpdateCustomerCommandValidator()
        {
            RuleFor(x => x.CustomerId)
                .NotEmpty()
                .WithMessage("CustomerId is required.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Name is required.")
                .MinimumLength(3)
                .WithMessage("Name must be at least 3 characters.")
                .MaximumLength(100)
                .WithMessage("Name must be at most 100 characters.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email is required.")
                .EmailAddress()
                .WithMessage("Email is not valid.")
                .MaximumLength(100)
                .WithMessage("Email must be at most 100 characters.");

            RuleFor(x => x.Phone)
                .NotEmpty()
                .WithMessage("Phone is required.")
                .Matches(@"^[0-9+\-\s()]+$")
                .WithMessage("Phone contains invalid characters.")
                .MinimumLength(5)
                .WithMessage("Phone must be at least 5 characters.")
                .MaximumLength(20)
                .WithMessage("Phone must be at most 20 characters.");

            RuleFor(x => x.Notes)
                .MaximumLength(500)
                .WithMessage("Notes must be at most 500 characters.");
        }
    }
}
