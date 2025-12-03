using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Entities.Rooms.Exceptions;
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
    public record DeleteRoomCommand : IRequest<Either<RoomException, Room>>
    {
        public required Guid RoomId { get; init; }
    }

    public class DeleteRoomCommandHandler(
        IRoomRepository roomRepository,
        IRoomQueries roomQueries) : IRequestHandler<DeleteRoomCommand, Either<RoomException, Room>>
    {
        public async Task<Either<RoomException, Room>> Handle(
            DeleteRoomCommand request,
            CancellationToken cancellationToken)
        {
            var roomId = new RoomId(request.RoomId);
            var room = await roomQueries.GetByIdAsync(roomId, cancellationToken);
            return await room.MatchAsync(
                r => DeleteEntity(r, cancellationToken),
                () => new RoomNotFoundException(roomId));
        }

        private async Task<Either<RoomException, Room>> DeleteEntity(
            Room room,
            CancellationToken cancellationToken)
        {
            try
            {
                return await roomRepository.DeleteAsync(room, cancellationToken);
            }
            catch (Exception exception)
            {
                return new UnhandledRoomException(room.Id, exception);
            }
        }
    }
}
