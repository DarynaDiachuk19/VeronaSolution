using Domain.Rooms;
using LanguageExt.ClassInstances;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Entities.Rooms.Exceptions
{
    public abstract class RoomException : Exception
    {
        public RoomId RoomId { get; }

        protected RoomException(RoomId roomId, string message, Exception? innerException = null)
            : base(message, innerException)
        {
            RoomId = roomId;
        }
    }

    public class RoomAlreadyExistException : RoomException
    {
        public RoomAlreadyExistException(RoomId roomId)
            : base(roomId, $"Room already exists under id {roomId}") { }
    }

    public class RoomNotFoundException : RoomException
    {
        public RoomNotFoundException(RoomId roomId)
            : base(roomId, $"Room not found under id {roomId}") { }
    }

    public class UnhandledRoomException : RoomException
    {
        public UnhandledRoomException(RoomId roomId, Exception? innerException = null)
            : base(roomId, "Unexpected error occurred", innerException) { }
    }

}
