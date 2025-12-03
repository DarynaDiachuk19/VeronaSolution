using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Options;

namespace Domain.Bookings
{
    public class BookingOption
    {
        public BookingId BookingId { get;}
        public Booking? Booking { get; private set; }
        public OptionId OptionId { get;}
        public Option? Option { get; private set; }

        private BookingOption(OptionId optionId, BookingId bookingId)
            => (OptionId, BookingId) = (optionId, bookingId);

        public static BookingOption New(OptionId optionId, BookingId bookingId)
            => new(optionId, bookingId);

    }
}
