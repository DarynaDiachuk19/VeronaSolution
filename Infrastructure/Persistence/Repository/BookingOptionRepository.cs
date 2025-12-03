using Application.Common.Interfaces.Repositories;
using Domain.Bookings;
using LanguageExt.ClassInstances;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Repository
{
    public class BookingOptionRepository(ApplicationDbContext context) : IBookingOptionRepository
    {
        public async Task<IReadOnlyList<BookingOption>> AddRangeAsync(
            IReadOnlyList<BookingOption> entities,
            CancellationToken cancellationToken)
        {
            await context.BookingOptions.AddRangeAsync(entities, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            return entities;
        }

        public async Task<IReadOnlyList<BookingOption>> RemoveRangeAsync(
            IReadOnlyList<BookingOption> entities,
            CancellationToken cancellationToken)
        {
            context.BookingOptions.RemoveRange(entities);
            await context.SaveChangesAsync(cancellationToken);

            return entities;
        }

        public async Task<IReadOnlyList<BookingOption>> GetByBookingIdAsync(
            BookingId bookingId,
            CancellationToken cancellationToken)
        {
            return await context.BookingOptions
                .AsNoTracking()
                .Where(x => x.BookingId.Equals(bookingId))
                .ToListAsync(cancellationToken);
        }
    }
}
