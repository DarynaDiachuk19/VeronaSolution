using Domain.Bookings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Rooms
{
    public class Room
    {
        public RoomId Id { get; }
        public int Number { get; private set; }
        public RoomType RoomType { get; private set; }
        public int Capacity { get; private set; }
        public decimal PricePerNight { get; private set; }
        public string? Description { get; private set; }
        public bool IsAvailable { get; private set; }
        public string? ImgUrl { get; private set; }
        public ICollection<Booking> Bookings { get; private set; } = [];

        private Room(RoomId id, int number, RoomType roomType, int capacity, decimal pricePerNight, string? description, bool isAvailable, string? imgUrl)
        {
            Id = id;
            Number = number;
            RoomType = roomType;
            Capacity = capacity;
            PricePerNight = pricePerNight;
            Description = description;
            IsAvailable = isAvailable;
            ImgUrl = imgUrl;
        }

        public static Room New(RoomId id, int number, RoomType roomType, int capacity, decimal pricePerNight, string? description = null, bool isAvailable = true, string? imgUrl = null)
        {
            return new Room(
                id,
                number,
                roomType,
                capacity,
                pricePerNight,
                description,
                isAvailable,
                imgUrl
            );
        }

        public void UpdateRoom(int number, RoomType roomType, int capacity, decimal pricePerNight, string? description, bool isAvailable, string? imgUrl)
        {
            Number = number;
            RoomType = roomType;
            Capacity = capacity;
            PricePerNight = pricePerNight;
            Description = description;
            IsAvailable = isAvailable;
            ImgUrl = imgUrl;
        }

        public void SetAvailability(bool available)
        {
            IsAvailable = available;
        }
    }
}
