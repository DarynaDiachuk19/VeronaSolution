using Application.Entities.Customers.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace API.Modules.Errors
{
    public static class CustomerErrorFactory
    {
        public static ObjectResult ToObjectResult(this CustomerException error)
        {
            return new ObjectResult(error.Message)
            {
                StatusCode = error switch
                {
                    CustomerAlreadyExistException => StatusCodes.Status409Conflict,
                    UnhandledCustomerException => StatusCodes.Status500InternalServerError,
                    CustomerNotFoundException => StatusCodes.Status404NotFound,
                    _ => throw new NotImplementedException("Customer error handler does not implemented")
                }
            };
        }
    }
}
