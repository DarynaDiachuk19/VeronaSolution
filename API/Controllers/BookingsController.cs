using Api.Dtos;
using API.Modules.Errors;
using API.Modules.Validators;
using API.Services.Abstract;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Queries;
using Application.Entities.Bookings.Commands;
using Application.Entities.Bookings.Exceptions;
using Domain.Bookings;
using Domain.Customers;
using Domain.Options;
using Domain.Rooms;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace API.Controllers
{
    [Route("bookings")]
    [ApiController]
    public class BookingsController(IBookingQueries bookingQueries, ISender sender, IBookingsControllerService controllerService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<BookingDto>>> GetBookings(CancellationToken cancellationToken)
        {
            var bookings = await bookingQueries.GetAllAsync(cancellationToken);
            return bookings.Select(BookingDto.FromDomainModel).ToList();
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BookingDto>> Get(
       [FromRoute] Guid id,
       CancellationToken cancellationToken)
        {
            var entity = await controllerService.Get(id, cancellationToken);

            return entity.Match<ActionResult<BookingDto>>(
                e => e,
                () => NotFound());
        }

        [HttpPost]
        public async Task<ActionResult<BookingDto>> CreateBooking(
        [FromBody] CreateBookingDto request,
        CancellationToken cancellationToken)
        {
           
            var input = new CreateBookingCommand
            {
                CustomerId=  new CustomerId(request.CustomerId),
                RoomId = new RoomId(request.RoomId),
                CheckIn = request.CheckIn,
                CheckOut = request.CheckOut,
                Options = request.Options
            };

            var newBooking = await sender.Send(input, cancellationToken);

            return newBooking.Match<ActionResult<BookingDto>>(
                b => BookingDto.FromDomainModel(b),
                e => e.ToObjectResult());
        }

        [HttpPut]
        public async Task<ActionResult<BookingDto>> UpdateBooking(
        [FromBody] UpdateBookingDto request,
        CancellationToken cancellationToken)
        {
            var input = new UpdateBookingCommand
            {
                BookingId = request.BookingId,
                CustomerId = new CustomerId(request.CustomerId),
                RoomId = new RoomId(request.RoomId),
                CheckIn = request.CheckIn,
                CheckOut = request.CheckOut,
                Options = request.Options
            };

            var updatedBooking = await sender.Send(input, cancellationToken);

            return updatedBooking.Match<ActionResult<BookingDto>>(
                b => BookingDto.FromDomainModel(b),
                e => e.ToObjectResult());
        }

        [HttpDelete("{bookingId:guid}")]
        public async Task<ActionResult<BookingDto>> DeleteBooking(
        [FromRoute] Guid bookingId,
        CancellationToken cancellationToken)
        {
            var input = new DeleteBookingCommand
            {
                BookingId = bookingId
            };

            var result = await sender.Send(input, cancellationToken);

            return result.Match<ActionResult<BookingDto>>(
                b => BookingDto.FromDomainModel(b),
                e => e.ToObjectResult());
        }

    }

}
