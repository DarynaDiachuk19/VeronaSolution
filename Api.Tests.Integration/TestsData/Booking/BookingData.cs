using Domain.Bookings;
using Domain.Customers;
using Domain.Options;
using Domain.Rooms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestsData.BookingData
{
    public static class BookingData
    {
        public static Booking FirstTestBooking()
            => Booking.New(
                BookingId.New(),
                CustomerId.New(),
                RoomId.New(),
                checkIn: DateTime.UtcNow.AddDays(1),
                checkOut: DateTime.UtcNow.AddDays(5),
                []
            );

        public static Booking SecondTestBooking()
            => Booking.New(
                BookingId.New(),
                CustomerId.New(),
                RoomId.New(),
                checkIn: DateTime.UtcNow.AddDays(2),
                checkOut: DateTime.UtcNow.AddDays(6),
                []
            );

        public static Booking ThirdTestBooking()
            => Booking.New(
                BookingId.New(),
                CustomerId.New(),
                RoomId.New(),
                checkIn: DateTime.UtcNow.AddDays(3),
                checkOut: DateTime.UtcNow.AddDays(7),
                []
            );

        public static BookingOption FirstTestBookingOption(BookingId bookingId, OptionId optionId)
            => BookingOption.New(optionId, bookingId);

        public static BookingOption SecondTestBookingOption(BookingId bookingId, OptionId optionId)
            => BookingOption.New(optionId, bookingId);

        public static BookingOption ThirdTestBookingOption(BookingId bookingId, OptionId optionId)
            => BookingOption.New(optionId, bookingId);
    }
}

