using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Entities.Bookings.Commands;
using Application.Entities.Bookings.Exceptions;
using Application.Entities.Customers.Exceptions;
using Application.Entities.Rooms.Commands;
using Domain.Bookings;
using Domain.Customers;
using Domain.Rooms;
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
    public record CreateCustomerCommand : IRequest<Either<CustomerException, Customer>>
    {
        public required string Name { get; init; }
        public required string Email { get; init; }
        public required string Phone { get; init; }
        public required string Notes { get; init; }
    }
    public class CreateCustomerCommandHandler(ICustomerRepository customerRepository): IRequestHandler<CreateCustomerCommand, Either<CustomerException, Customer>>
    {
        
            public async Task<Either<CustomerException, Customer>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
            {
                var existingCustomer = await customerRepository.GetByEmailAsync(request.Email, cancellationToken);
                return await existingCustomer.MatchAsync(
                    c => new CustomerAlreadyExistException(c.Id),
                    () => CreateEntity(request, cancellationToken));

               
            }

            private async Task<Either<CustomerException, Customer>> CreateEntity(CreateCustomerCommand request, CancellationToken cancellationToken)
            {
                try
                {
                    var customer = await customerRepository.AddAsync(Customer.New(CustomerId.New(), request.Name, request.Email, request.Phone, request.Notes), cancellationToken);

                    return customer;
                }
                catch (Exception exception)
                {
                return new UnhandledCustomerException(CustomerId.Empty(), exception);
            }
            }

    }
}
