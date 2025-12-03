using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Common.Settings;
using Domain.Bookings;
using Domain.Options;
using Domain.Rooms;
using LanguageExt;
using LanguageExt.ClassInstances;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Repository
{
    internal class RoomRepository : IRoomRepository, IRoomQueries
    {
        private readonly ApplicationDbContext _context;
        public RoomRepository(ApplicationDbContext context, ApplicationSettings settings)
        {
            var connectionString = settings.ConnectionStrings.DefaultConnection;
            _context = context;
        }

        public async Task<Option<Room>> GetByIdAsync(RoomId id, CancellationToken cancellationToken)
        {
            var entity = await _context.Rooms
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id.Equals(id), cancellationToken);

            return entity ?? Option<Room>.None;
        }


        public async Task<Room> AddAsync(Room entity, CancellationToken cancellationToken)
        {
            var result = await _context.Rooms.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return entity;
        }

        public async Task<Room> UpdateAsync(Room entity, CancellationToken cancellationToken)
        {
            _context.Rooms.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return entity;
        }

        public async Task<Room> DeleteAsync(Room entity, CancellationToken cancellationToken)
        {
            _context.Rooms.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return entity;
        }

        public async Task<Option<Room>> GetByNumberAsync(int number, CancellationToken cancellationToken)
        {
            var entity = await _context.Rooms
                .AsNoTracking().FirstOrDefaultAsync(x => x.Number == number, cancellationToken);

            return entity ?? Option<Room>.None;
        }

        public async Task<IReadOnlyList<Room>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Rooms.ToListAsync(cancellationToken);
        }
    }
}
