using Domain.Rooms;

namespace TestsData.RoomData
{
    public static class RoomData
    {
        public static Room FirstTestRoom() 
            => Room.New(RoomId.New(), 120, RoomType.Standard, 2, 1200, "Standard good room", true, "futurePhoto");

        public static Room SecondTestRoom() 
            => Room.New(RoomId.New(), 220, RoomType.Comfort, 3, 2200, "Comfort good room", false, "futurePhoto");

        public static Room ThirdTestRoom() 
            => Room.New(RoomId.New(), 444, RoomType.Family, 4, 3500, "Family good room", true, "futurePhoto");
    }
}
