using Domain.Customers;
using LanguageExt.ClassInstances;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Entities.Customers.Exceptions
{
    public abstract class CustomerException(CustomerId customerId, string message, Exception? innerException = null)
    : Exception(message, innerException)
    {
        public CustomerId CustomerId { get; } = customerId;
    }

    public class CustomerAlreadyExistException(CustomerId customerId) : CustomerException(customerId, $"Customer already exists under id {customerId}");

    public class CustomerNotFoundException(CustomerId customerId) : CustomerException(customerId, $"Customer not found under id {customerId}");

    public class UnhandledCustomerException(CustomerId customerId, Exception? innerException = null)
        : CustomerException(customerId, "Unexpected error occurred", innerException);
}
