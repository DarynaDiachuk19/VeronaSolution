using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Common.Settings;
using Domain.Bookings;
using Domain.Customers;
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
    internal class BookingRepository : IBookingRepository, IBookingQueries
    {
        private readonly ApplicationDbContext _context;
        public BookingRepository(ApplicationDbContext context, ApplicationSettings settings)
        {
            var connectionString = settings.ConnectionStrings.DefaultConnection;
            _context = context;
        }

        public async Task<Option<Booking>> GetByIdAsync(BookingId id, CancellationToken cancellationToken)
        {
            var entity = await _context.Bookings
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id.Equals(id), cancellationToken);

            return entity ?? Option<Booking>.None;
        }

        public async Task<Booking> AddAsync(Booking entity, CancellationToken cancellationToken)
        {
           var result = await _context.Bookings.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return entity;
        }
        public async Task<Booking> UpdateAsync(Booking entity, CancellationToken cancellationToken)
        {
            _context.Bookings.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return entity;
        }

        public async Task<Booking> DeleteAsync(Booking entity, CancellationToken cancellationToken)
        {
            _context.Bookings.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return entity;
        }


        public async Task<Option<Booking>> GetByCustomerIdAsync(CustomerId customerId, CancellationToken cancellationToken)
        {
            var entity =  await _context.Bookings
                .AsNoTracking().FirstOrDefaultAsync(x => x.CustomerId == customerId, cancellationToken);

            return entity?? Option<Booking>.None;
        }

        public async Task<Option<Booking>> GetByRoomIdAsync(RoomId roomId, CancellationToken cancellationToken)
        {
            var entity = await _context.Bookings
                .AsNoTracking().FirstOrDefaultAsync(x => x.RoomId == roomId, cancellationToken);

            return entity ?? Option<Booking>.None;
        }

        public async Task<IReadOnlyList<Booking>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Bookings
                .Include(x => x.Options)!
                .ThenInclude(x => x.Option)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
    }
}
