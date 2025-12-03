using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Entities.Bookings.Commands;
using Application.Entities.Bookings.Exceptions;
using Application.Entities.Customers.Exceptions;
using Domain.Bookings;
using Domain.Customers;
using Domain.Rooms;
using LanguageExt;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unit = LanguageExt.Unit;

namespace Application.Entities.Customers.Commands
{
    public record UpdateCustomerCommand : IRequest<Either<CustomerException, Customer>>
    {
        public required Guid CustomerId { get; set; }
        public required string Name { get; init; }
        public required string Email { get; init; }
        public required string Phone { get; init; }
        public required string Notes { get; init; }
    }

    public class UpdateCustomerCommandHandler(
    ICustomerRepository customerRepository,
    ICustomerQueries customerQueries) : IRequestHandler<UpdateCustomerCommand, Either<CustomerException, Customer>>
    {
        public async Task<Either<CustomerException, Customer>> Handle(
            UpdateCustomerCommand request,
            CancellationToken cancellationToken)
        {
            var customerId = new CustomerId(request.CustomerId);

            var customer = await customerQueries.GetByIdAsync(customerId, cancellationToken);
            return await customer.MatchAsync(
                c => CheckDuplicates(c.Id, request.Email, cancellationToken)
                .BindAsync(_ => UpdateEntity(request, c, cancellationToken)),
                () => new CustomerNotFoundException(customerId));
        }

        private async Task<Either<CustomerException, Customer>> UpdateEntity(
            UpdateCustomerCommand request,
            Customer customer,
            CancellationToken cancellationToken)
        {
            try
            {
                customer.UpdateCustomer(request.Name, request.Email, request.Phone, request.Notes);

                return await customerRepository.UpdateAsync(customer, cancellationToken);
            }
            catch (Exception exception)
            {
                return new UnhandledCustomerException(customer.Id, exception);
            }
        }

        private async Task<Either<CustomerException, Unit>> CheckDuplicates(
            CustomerId currentCustomerId,
            string Email,
            CancellationToken cancellationToken)
        {
            var customer = await customerRepository.GetByEmailAsync(Email, cancellationToken);

            return customer.Match<Either<CustomerException, Unit>>(
                c => c.Id.Equals(currentCustomerId) ? Unit.Default : new CustomerAlreadyExistException(c.Id),
                () => Unit.Default);

        }
    }
}
