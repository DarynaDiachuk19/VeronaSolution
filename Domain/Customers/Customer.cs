using Domain.Bookings;
using Domain.Rooms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Customers
{
    public class Customer
    {
        public CustomerId Id { get; }
        public string Name { get; private set; }
        public string? Email { get; private set; }
        public string? Phone { get; private set; }
        public string? Notes { get; private set; }
        public ICollection<Booking> Bookings { get; private set; } = [];

        private Customer(CustomerId id, string name, string? email, string? phone, string? notes)
        {
            Id = id;
            Name = name;
            Email = email;
            Phone = phone;
            Notes = notes;
        }

        public static Customer New(CustomerId id, string name, string? email = null, string? phone = null, string? notes = null)
        {
            return new Customer(
                id,
                name,
                email,
                phone,
                notes
            );
        }

        public void UpdateCustomer(string name, string? email, string? phone, string? notes)
        {
            Name = name;
            Email = email;
            Phone = phone;
            Notes = notes;
        }
    }
}
