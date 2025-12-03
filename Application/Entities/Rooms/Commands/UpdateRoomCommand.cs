using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Entities.Bookings.Commands;
using Application.Entities.Bookings.Exceptions;
using Application.Entities.Options.Exceptions;
using Application.Entities.Rooms.Exceptions;
using Domain.Bookings;
using Domain.Customers;
using Domain.Options;
using Domain.Rooms;
using LanguageExt;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unit = LanguageExt.Unit;

namespace Application.Entities.Rooms.Commands
{
    public record UpdateRoomCommand : IRequest<Either<RoomException, Room>>
    {
        public required Guid RoomId { get; set; }
        public required int Number { get; init; }
        public required RoomType RoomType { get; init; }
        public required int Capacity { get; init; }
        public required decimal PricePerNight { get; init; }
        public string? Description { get; init; }
        public bool IsAvailable { get; init; } = true;
        public string? ImgUrl { get; init; }
    }

    public class UpdateRoomCommandHandler(
    IRoomRepository roomRepository,
    IRoomQueries roomQueries) : IRequestHandler<UpdateRoomCommand, Either<RoomException, Room>>
    {
        public async Task<Either<RoomException, Room>> Handle(
             UpdateRoomCommand request,
             CancellationToken cancellationToken)
        {
            var roomId = new RoomId(request.RoomId);

            var room = await roomQueries.GetByIdAsync(roomId, cancellationToken);
            return await room.MatchAsync(
                r => CheckDuplicates(r.Id, request.Number, cancellationToken)
                .BindAsync(_ => UpdateEntity(request, r, cancellationToken)),
                () => new RoomNotFoundException(roomId));
        }

        

        private async Task<Either<RoomException, Room>> UpdateEntity(
            UpdateRoomCommand request,
            Room room,
            CancellationToken cancellationToken)
        {
            try
            {
                room.UpdateRoom(request.Number, request.RoomType, request.Capacity, request.PricePerNight, request.Description, request.IsAvailable, request.ImgUrl);

                return await roomRepository.UpdateAsync(room, cancellationToken);
            }
            catch (Exception exception)
            {
                return new UnhandledRoomException(room.Id, exception);
            }
        }

        private async Task<Either<RoomException, Unit>> CheckDuplicates(
            RoomId currentRoomId,
            int Number,
            CancellationToken cancellationToken)
        {
            var room = await roomRepository.GetByNumberAsync(Number, cancellationToken);

            return room.Match<Either<RoomException, Unit>>(
                r => r.Id.Equals(currentRoomId) ? Unit.Default : new RoomAlreadyExistException(r.Id),
                () => Unit.Default);
        }
    }
}
