using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Bookings
{
    public record BookingId(Guid Value)
    {
        public static BookingId Empty() => new(Guid.Empty);
        public static BookingId New() => new(Guid.NewGuid());
        public override string ToString() => Value.ToString();
    }
}
