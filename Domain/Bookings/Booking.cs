using Domain.Customers;
using Domain.Rooms;
using Domain.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Domain.Bookings
{
    public class Booking
    {
        public BookingId Id { get; }

        public CustomerId CustomerId { get; private set; }
        public Customer? Customer { get; private set; }

        public RoomId RoomId { get; private set; }
        public Room? Room { get; private set; }

        public DateTime CheckIn { get; private set; }
        public DateTime CheckOut { get; private set; }
        public decimal TotalPrice { get; private set; }
        public BookingStatus Status { get; private set; }
        public DateTime CreatedAt { get; }
        public DateTime? UpdatedAt { get; private set; }
        public ICollection<BookingOption>? Options { get; private set; } = [];

        private Booking(BookingId id, CustomerId customerId, RoomId roomId, DateTime checkIn, DateTime checkOut, decimal totalPrice, BookingStatus status, DateTime createdAt, DateTime? updatedAt)
        {
            Id = id;
            CustomerId = customerId;
            RoomId = roomId;
            CheckIn = checkIn;
            CheckOut = checkOut;
            TotalPrice = totalPrice;
            Status = status;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        public static Booking New(BookingId id, CustomerId customerId,RoomId roomId,DateTime checkIn,DateTime checkOut, ICollection<BookingOption> options)
        {
            return new Booking(
                id,
                customerId,
                roomId,
                checkIn,
                checkOut,
                0,
                BookingStatus.Pending,
                DateTime.UtcNow,
                null)
            {
                Options = options
            };
        }


        public void UpdateBooking(CustomerId customerId, RoomId roomId, DateTime checkIn, DateTime checkOut)
        {
            CustomerId = customerId;
            RoomId = roomId;
            CheckIn = checkIn;
            CheckOut = checkOut;
            UpdatedAt = DateTime.UtcNow;
        }

        
        
    }
}
