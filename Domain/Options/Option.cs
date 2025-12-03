using Domain.Bookings;
using Domain.Rooms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Options
{
    public class Option
    {
        public OptionId Id { get; }
        public string? Name { get; private set; }
        public string? Description { get; private set; }
        public bool IsActive { get; private set; }
        public ICollection<BookingOption>? Bookings { get; private set; } = [];

        private Option(OptionId id, string name, string? description, bool isActive)
        {
            Id = id;
            Name = name;
            Description = description;
            IsActive = isActive;
        }

        public static Option New(OptionId id, string name, string? description = null)
        {
            return new Option(
                id,
                name,
                description,
                true 
            );
        }

        public void UpdateService(string name, string? description, bool isActive)
        {
            Name = name;
            Description = description;
            IsActive = isActive;
        }

        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
