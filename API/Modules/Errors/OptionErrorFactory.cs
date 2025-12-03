using Application.Entities.Options.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace API.Modules.Errors
{
    public static class OptionErrorFactory
    {
        public static ObjectResult ToObjectResult(this OptionException error)
        {
            return new ObjectResult(error.Message)
            {
                StatusCode = error switch
                {
                    OptionAlreadyExistException => StatusCodes.Status409Conflict,
                    UnhandledOptionException => StatusCodes.Status500InternalServerError,
                    OptionNotFoundException => StatusCodes.Status404NotFound,
                    _ => throw new NotImplementedException("Option error handler does not implemented")
                }
            };
        }
    }
}
