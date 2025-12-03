using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Entities.Customers.Exceptions;
using Application.Entities.Options.Commands;
using Application.Entities.Rooms.Exceptions;
using Domain.Bookings;
using Domain.Options;
using Domain.Rooms;
using LanguageExt;
using LanguageExt.ClassInstances;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Entities.Rooms.Commands
{
    public record CreateRoomCommand : IRequest<Either<RoomException, Room>>
    {
        public required int Number { get; init; }
        public required RoomType RoomType { get; init; }
        public required int Capacity { get; init; }
        public required decimal PricePerNight { get; init; }
        public string? Description { get; init; }
        public bool IsAvailable { get; init; } = true;
        public string? ImgUrl { get; init; }
    }

    public class CreateRoomCommandHandler(IRoomRepository roomRepository) : IRequestHandler<CreateRoomCommand, Either<RoomException, Room>>
    {
        public async Task<Either<RoomException, Room>> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
        {
            var existingRoom = await roomRepository.GetByNumberAsync(request.Number, cancellationToken);
            return await existingRoom.MatchAsync(
                   r => new RoomAlreadyExistException(r.Id),
                   () => CreateEntity(request, cancellationToken));

        }

        private async Task<Either<RoomException, Room>> CreateEntity(CreateRoomCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var room = await roomRepository.AddAsync(Room.New(RoomId.New(), request.Number, request.RoomType, request.Capacity, request.PricePerNight, request.Description, request.IsAvailable, request.ImgUrl), cancellationToken);

                return room;
            }
            catch (Exception exception)
            {
                return new UnhandledRoomException(RoomId.Empty(), exception);
            }
        }
    }
}
