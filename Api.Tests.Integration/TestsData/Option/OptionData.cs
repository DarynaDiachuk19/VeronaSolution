using Domain.Bookings;
using Domain.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestsData.OptionData
{
    public static class OptionData
    {
        public static Option FirstTestOption()
        => Option.New(OptionId.New(), "First test option", "Description for first option");

        public static Option SecondTestOption()
            => Option.New(OptionId.New(), "Second test option", "Description for second option");

        public static Option ThirdTestOption()
            => Option.New(OptionId.New(), "Third test option", "Description for third option");

        public static BookingOption FirstTestBookingOption(BookingId bookingId, OptionId optionId)
            => BookingOption.New(optionId, bookingId);

        public static BookingOption SecondTestBookingOption(BookingId bookingId, OptionId optionId)
            => BookingOption.New(optionId, bookingId);

        public static BookingOption ThirdTestBookingOption(BookingId bookingId, OptionId optionId)
            => BookingOption.New(optionId, bookingId);
    }
}
