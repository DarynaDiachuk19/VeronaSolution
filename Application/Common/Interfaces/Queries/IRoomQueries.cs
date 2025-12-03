using Domain.Rooms;
using LanguageExt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Interfaces.Queries
{
    public interface IRoomQueries
    {
        Task<IReadOnlyList<Room>> GetAllAsync(CancellationToken cancellationToken);
        Task<Option<Room>> GetByIdAsync(RoomId id, CancellationToken cancellationToken);
    }

}
