using Domain.Bookings;
using LanguageExt.ClassInstances;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Entities.Bookings.Exceptions
{
    public abstract class BookingException(BookingId bookingId, string message, Exception? innerException = null)
    : Exception(message, innerException)
    {
        public BookingId BookingId { get; } = bookingId;
    }

    public class BookingAlreadyExistException(BookingId bookingId) : BookingException(bookingId, $"Booking already exists under id {bookingId}");

    public class BookingNotFoundException(BookingId bookingId) : BookingException(bookingId, $"Booking not found under id {bookingId}");

    public class BookingOptionsNotFoundException(BookingId bookingId, IReadOnlyList<Guid> optionIds)
        : BookingException(bookingId, $"Booking options not found: {string.Join(", ", optionIds)}");

    public class UnhandledBookingException(BookingId bookingId, Exception? innerException = null)
        : BookingException(bookingId, "Unexpected error occurred", innerException);
}
