using Api.Dtos;
using API.Services.Abstract;
using Application.Common.Interfaces.Queries;
using Domain.Options;
using Domain.Rooms;
using LanguageExt;

namespace API.Services.Implementation
{
    public class RoomsControllerService(IRoomQueries roomQueries) : IRoomsControllerService
    {
        public async Task<Option<RoomDto>> Get(Guid id, CancellationToken cancellationToken)
        {
            var entity = await roomQueries.GetByIdAsync(new RoomId(id), cancellationToken);

            return entity.Match(
                r => RoomDto.FromDomainModel(r),
                () => Option<RoomDto>.None);
        }
    }
}
