using Api.Dtos;
using FluentValidation;

namespace API.Modules.Validators
{
    public class CreateRoomDtoValidator : AbstractValidator<CreateRoomDto>
    {
        public CreateRoomDtoValidator() 
        {
            RuleFor(x => x.Number)
               .GreaterThan(0)
               .WithMessage("Room number must be greater than 0.");

            RuleFor(x => x.Capacity)
                .GreaterThan(0)
                .WithMessage("Capacity must be greater than 0.")
                .LessThanOrEqualTo(20)
                .WithMessage("Capacity is unrealistically high.");

            RuleFor(x => x.PricePerNight)
                .GreaterThan(0)
                .WithMessage("Price must be positive.");

            RuleFor(x => x.Description)
                .MaximumLength(500)
                .WithMessage("Description must be at most 500 characters.");
        }
    }
}
