using Application.Entities.Bookings.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace API.Modules.Errors
{
    public static class BookingErrorFactory
    {
        public static ObjectResult ToObjectResult(this BookingException error)
        {
            return new ObjectResult(error.Message)
            {
                StatusCode = error switch
                {
                    BookingAlreadyExistException => StatusCodes.Status409Conflict,
                    UnhandledBookingException => StatusCodes.Status500InternalServerError,
                    BookingNotFoundException or BookingOptionsNotFoundException => StatusCodes.Status404NotFound,
                    _ => throw new NotImplementedException("Booking error handler does not implemented")
                }
            };
        }
    }
}
