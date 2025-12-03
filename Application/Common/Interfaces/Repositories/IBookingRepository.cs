using Domain.Bookings;
using Domain.Customers;
using Domain.Rooms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories
{
    public interface IBookingRepository
    {
        Task<Booking> AddAsync(Booking entity, CancellationToken cancellationToken);
        Task<Option<Booking>> GetByCustomerIdAsync(CustomerId customerId, CancellationToken cancellationToken);
        Task<Option<Booking>> GetByRoomIdAsync(RoomId roomId, CancellationToken cancellationToken);
        Task<Booking> UpdateAsync(Booking entity, CancellationToken cancellationToken);
        Task<Booking> DeleteAsync(Booking entity, CancellationToken cancellationToken);
    }
}
