using Api.Dtos;
using API.Dtos;
using API.Modules.Errors;
using API.Modules.Validators;
using API.Services.Abstract;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Queries;
using Application.Entities.Bookings;
using Application.Entities.Customers.Commands;
using Domain.Customers;
using Domain.Options;
using Domain.Rooms;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("customers")]
    [ApiController]
    public class CustomersController(ICustomerQueries customerQueries, ISender sender, ICustomersControllerService controllerService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<CustomerDto>>> GetCustomers(CancellationToken cancellationToken)
        {
            var customers = await customerQueries.GetAllAsync(cancellationToken);
            return customers.Select(CustomerDto.FromDomainModel).ToList();
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CustomerDto>> Get(
       [FromRoute] Guid id,
       CancellationToken cancellationToken)
        {
            var entity = await controllerService.Get(id, cancellationToken);

            return entity.Match<ActionResult<CustomerDto>>(
                e => e,
                () => NotFound());
        }

        [HttpPost]
        public async Task<ActionResult<CustomerDto>> CreateCustomer(
            [FromBody] CreateCustomerDto request,
            CancellationToken cancellationToken)
        {
            var input = new CreateCustomerCommand
            {
                Name = request.Name,
                Email = request.Email,
                Phone = request.Phone,
                Notes = request.Notes
            };

            var newCustomer = await sender.Send(input, cancellationToken);

            return newCustomer.Match<ActionResult<CustomerDto>>(
                c => CustomerDto.FromDomainModel(c),
                e => e.ToObjectResult());
        }

        [HttpPut]
        public async Task<ActionResult<CustomerDto>> UpdateCustomer(
        [FromBody] UpdateCustomerDto request,
        CancellationToken cancellationToken)
        {
            var input = new UpdateCustomerCommand
            {
                CustomerId = request.CustomerId,
                Name = request.Name,
                Email = request.Email,
                Phone = request.Phone,
                Notes = request.Notes
            };

            var updatedCustomer = await sender.Send(input, cancellationToken);

            return updatedCustomer.Match<ActionResult<CustomerDto>>(
                c => CustomerDto.FromDomainModel(c),
                e => e.ToObjectResult());
        }

        [HttpDelete("{customerId:guid}")]
        public async Task<ActionResult<CustomerDto>> DeleteProduct(
        [FromRoute] Guid customerId,
        CancellationToken cancellationToken)
        {
            var input = new DeleteCustomerCommand
            {
                CustomerId = customerId
            };

            var result = await sender.Send(input, cancellationToken);

            return result.Match<ActionResult<CustomerDto>>(
                c => CustomerDto.FromDomainModel(c),
                e => e.ToObjectResult());
        }

    }
}
