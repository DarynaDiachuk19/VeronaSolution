using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Entities.Rooms.Commands
{
    public class CreateRoomCommandValidator : AbstractValidator<CreateRoomCommand>
    {
        public CreateRoomCommandValidator() 
        {
            RuleFor(x => x.Number)
                   .GreaterThan(0)
                   .WithMessage("Room number must be greater than 0.");

            RuleFor(x => x.RoomType)
                .NotEmpty()
                .WithMessage("RoomType is required.")
                .WithMessage("RoomType must be at most 100 characters.");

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
//docker run --name verona-postgres -p 5432:5432 -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=4321 -e POSTGRES_DB=verona-db -d postgres
//Add-Migration Initial -Project Infrastructure -StartupProject API -OutputDir Persistence/Migrations