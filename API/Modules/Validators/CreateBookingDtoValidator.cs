using Api.Dtos;
using FluentValidation;

namespace API.Modules.Validators
{
    public class CreateBookingDtoValidator : AbstractValidator<CreateBookingDto>
    {
       public CreateBookingDtoValidator() 
        {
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

           
        } 
    }
}
