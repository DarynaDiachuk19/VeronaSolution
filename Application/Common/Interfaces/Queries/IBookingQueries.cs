using Domain.Bookings;
using Domain.Customers;
using Domain.Rooms;
using LanguageExt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Interfaces.Queries
{
    public interface IBookingQueries
    {
        Task<IReadOnlyList<Booking>> GetAllAsync(CancellationToken cancellationToken);
        Task<Option<Booking>> GetByIdAsync(BookingId id, CancellationToken cancellationToken);
    }
}
