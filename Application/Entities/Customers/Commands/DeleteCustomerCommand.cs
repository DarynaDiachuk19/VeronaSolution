using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Entities.Customers.Exceptions;
using Domain.Customers;
using LanguageExt;
using LanguageExt.ClassInstances;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Entities.Customers.Commands
{
    public record DeleteCustomerCommand : IRequest<Either<CustomerException, Customer>>
    {
        public required Guid CustomerId { get; init; }
    }

    public class DeleteCustomerCommandHandler(
        ICustomerRepository customerRepository,
        ICustomerQueries customerQueries) : IRequestHandler<DeleteCustomerCommand, Either<CustomerException, Customer>>
    {
        public async Task<Either<CustomerException, Customer>> Handle(
            DeleteCustomerCommand request,
            CancellationToken cancellationToken)
        {
            var customerId = new CustomerId(request.CustomerId);
            var customer = await customerQueries.GetByIdAsync(customerId, cancellationToken);
            return await customer.MatchAsync(
                c => DeleteEntity(c, cancellationToken),
                () => new CustomerNotFoundException(customerId));
        }

        private async Task<Either<CustomerException, Customer>> DeleteEntity(
            Customer customer,
            CancellationToken cancellationToken)
        {
            try
            {
                return await customerRepository.DeleteAsync(customer, cancellationToken);
            }
            catch (Exception exception)
            {
                return new UnhandledCustomerException(customer.Id, exception);
            }
        }
    }
}
