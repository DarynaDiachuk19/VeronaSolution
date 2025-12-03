using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Entities.Bookings.Commands;
using Application.Entities.Bookings.Exceptions;
using Domain.Bookings;
using LanguageExt;
using LanguageExt.ClassInstances;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Entities.Bookings.Commands
{
    public record DeleteBookingCommand : IRequest<Either<BookingException, Booking>>
    {
        public required Guid BookingId { get; init; }
    }

}

public class DeleteBookingCommandHandler(
    IBookingRepository bookingRepository, IBookingQueries bookingQueries) : IRequestHandler<DeleteBookingCommand, Either<BookingException, Booking>>
{
    public async Task<Either<BookingException, Booking>> Handle(
        DeleteBookingCommand request,
        CancellationToken cancellationToken)
    {
        var bookingId = new BookingId(request.BookingId);
        var booking = await bookingQueries.GetByIdAsync(bookingId, cancellationToken);
        return await booking.MatchAsync(
            b => DeleteEntity(b, cancellationToken),
            () => new BookingNotFoundException(bookingId));
    }

    private async Task<Either<BookingException, Booking>> DeleteEntity(
        Booking booking,
        CancellationToken cancellationToken)
    {
        try
        {
            return await bookingRepository.DeleteAsync(booking, cancellationToken);
        }
        catch (Exception exception)
        {
            return new UnhandledBookingException(booking.Id, exception);
        }
    }
}
