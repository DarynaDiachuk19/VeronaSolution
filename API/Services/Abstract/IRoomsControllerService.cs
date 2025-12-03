using Api.Dtos;
using LanguageExt;

namespace API.Services.Abstract
{
    public interface IRoomsControllerService
    {
        Task<Option<RoomDto>> Get(Guid id, CancellationToken cancellationToken);
    }
}
