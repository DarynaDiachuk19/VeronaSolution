using Domain.Bookings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Interfaces.Repositories
{
    public interface IBookingOptionRepository
    {
        Task<IReadOnlyList<BookingOption>> AddRangeAsync(IReadOnlyList<BookingOption> entities,CancellationToken cancellationToken);

        Task<IReadOnlyList<BookingOption>> RemoveRangeAsync(IReadOnlyList<BookingOption> entities,CancellationToken cancellationToken);

        Task<IReadOnlyList<BookingOption>> GetByBookingIdAsync(BookingId bookingId,CancellationToken cancellationToken);
    }
}
