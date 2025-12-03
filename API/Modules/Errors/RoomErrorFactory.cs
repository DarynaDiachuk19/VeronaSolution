using Application.Entities.Rooms.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace API.Modules.Errors
{
    public static class RoomErrorFactory
    {
        public static ObjectResult ToObjectResult(this RoomException error)
        {
            return new ObjectResult(error.Message)
            {
                StatusCode = error switch
                {
                    RoomAlreadyExistException => StatusCodes.Status409Conflict,
                    UnhandledRoomException => StatusCodes.Status500InternalServerError,
                    RoomNotFoundException => StatusCodes.Status404NotFound,
                    _ => throw new NotImplementedException("Product error handler does not implemented")
                }
            };
        }
    }
}
