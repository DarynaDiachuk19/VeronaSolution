using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Entities.Bookings.Commands
{
    public class UpdateBookingCommandValidator : AbstractValidator<UpdateBookingCommand>
    {
        public UpdateBookingCommandValidator()
        {
            RuleFor(x => x.BookingId)
                .NotEmpty()
                .WithMessage("BookingId is required.");

            RuleFor(x => x.CustomerId)
                .NotEmpty()
                .WithMessage("CustomerId is required.");

            RuleFor(x => x.RoomId)
                .NotEmpty()
                .WithMessage("RoomId is required.");

            RuleFor(x => x.CheckIn)
                .NotEmpty()
                .WithMessage("Check-in date is required.")
                .LessThan(x => x.CheckOut)
                .WithMessage("Check-in date must be earlier than check-out date.");

            RuleFor(x => x.CheckOut)
                .NotEmpty()
                .WithMessage("Check-out date is required.")
                .GreaterThan(x => x.CheckIn)
                .WithMessage("Check-out date must be later than check-in date.");

            RuleFor(x => x.Options)
                .NotEmpty();
            
        }
    }
}
