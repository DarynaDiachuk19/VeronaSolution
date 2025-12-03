using Domain.Bookings;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Api.Dtos
{
    public record BookingDto(
        Guid Id,
        Guid CustomerId,
        Guid RoomId,
        DateTime CheckIn,
        DateTime CheckOut,
        decimal TotalPrice,
        BookingStatus Status,
        DateTime CreatedAt,
        DateTime? UpdatedAt,
        IReadOnlyList<BookingOptionDto>? Options
    )
    {
        public static BookingDto FromDomainModel(Booking booking)
        {
            return new BookingDto(
                booking.Id.Value,
                booking.CustomerId.Value,
                booking.RoomId.Value,
                booking.CheckIn,
                booking.CheckOut,
                booking.TotalPrice,
                booking.Status,
                booking.CreatedAt,
                booking.UpdatedAt,
                booking.Options != null
                    ? booking.Options.Select(BookingOptionDto.FromDomainModel).ToList()
                    : []);
        }
    }

    public record CreateBookingDto(
    Guid CustomerId,
    Guid RoomId,
    DateTime CheckIn,
    DateTime CheckOut,
    IReadOnlyList<Guid> Options);

    public record UpdateBookingDto(
       Guid BookingId,
       Guid CustomerId,
       Guid RoomId,
       DateTime CheckIn,
       DateTime CheckOut,
       IReadOnlyList<Guid> Options);

    public record BookingOptionDto(OptionDto? Option)
    {
        public static BookingOptionDto FromDomainModel(BookingOption booking)
            => new(booking.Option == null ? null : OptionDto.FromDomainModel(booking.Option));
    }
}
    





