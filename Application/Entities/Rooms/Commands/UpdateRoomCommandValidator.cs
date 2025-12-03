using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Entities.Rooms.Commands
{
    public class UpdateRoomCommandValidator : AbstractValidator<UpdateRoomCommand>
    {
        public UpdateRoomCommandValidator()
        {
            RuleFor(x => x.RoomId)
                .NotEmpty()
                .WithMessage("RoomId is required.");

            RuleFor(x => x.Number)
                .GreaterThan(0)
                .WithMessage("Room number must be greater than 0.");

            RuleFor(x => x.RoomType)
                .NotEmpty()
                .WithMessage("RoomType is required.");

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

            RuleFor(x => x.ImgUrl)
                .MaximumLength(300)
                .WithMessage("Image URL must be at most 300 characters.");
        }
    }
}
