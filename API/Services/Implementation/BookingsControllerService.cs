using Api.Dtos;
using API.Services.Abstract;
using Application.Common.Interfaces.Queries;
using Domain.Bookings;
using Domain.Options;
using LanguageExt;

namespace API.Services.Implementation
{
    public class BookingsControllerService(IBookingQueries bookingQueries) : IBookingsControllerService
    {
        public async Task<Option<BookingDto>> Get(Guid id, CancellationToken cancellationToken)
        {
            var entity = await bookingQueries.GetByIdAsync(new BookingId(id), cancellationToken);

            return entity.Match(
                r => BookingDto.FromDomainModel(r),
                () => Option<BookingDto>.None);
        }
    }
}
