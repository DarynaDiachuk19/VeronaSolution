using Domain.Bookings;
using Domain.Rooms;

namespace Api.Dtos
{
    public record RoomDto(
        Guid Id,
        int Number,
        string RoomType,
        int Capacity,
        decimal PricePerNight,
        string? Description,
        bool IsAvailable,
        string? ImgUrl)
    {
        public static RoomDto FromDomainModel(Room room)
            => new(
                room.Id.Value,
                room.Number,
                room.RoomType.ToString(),
                room.Capacity,
                room.PricePerNight,
                room.Description,
                room.IsAvailable,
                room.ImgUrl
            );
    }

    public record CreateRoomDto(
        int Number,
        string RoomType,
        int Capacity,
        decimal PricePerNight,
        string? Description,
        bool IsAvailable = true,
        string? ImgUrl = null
    );

    public record UpdateRoomDto(
        Guid Id,
        int Number,
        string RoomType,
        int Capacity,
        decimal PricePerNight,
        string? Description,
        bool IsAvailable,
        string? ImgUrl
    );
}
