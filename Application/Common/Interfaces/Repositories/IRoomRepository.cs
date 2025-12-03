using Domain.Rooms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories
{
    public interface IRoomRepository
    {
        Task<Room> AddAsync(Room entity, CancellationToken cancellationToken);
        Task<Option<Room>> GetByNumberAsync(int number, CancellationToken cancellationToken);
        Task<Room> UpdateAsync(Room entity, CancellationToken cancellationToken);
        Task<Room> DeleteAsync(Room entity, CancellationToken cancellationToken);
    }
}
