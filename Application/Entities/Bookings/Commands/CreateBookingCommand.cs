using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Entities.Bookings.Exceptions;
using Application.Entities.Rooms.Commands;
using Domain.Bookings;
using Domain.Customers;
using Domain.Options;
using Domain.Rooms;
using LanguageExt;
using LanguageExt.ClassInstances;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unit = LanguageExt.Unit;

namespace Application.Entities.Bookings.Commands
{
    public record CreateBookingCommand : IRequest<Either<BookingException, Booking>>
    {
        public required CustomerId CustomerId { get; init; }
        public required RoomId RoomId { get; init; }
        public required DateTime CheckIn { get; init; }
        public required DateTime CheckOut { get; init; }
        public required IReadOnlyList<Guid> Options { get; init; }
        
    }

    public class CreateBookingCommandHandler(IBookingRepository bookingRepository, IOptionRepository optionRepository) : IRequestHandler<CreateBookingCommand, Either<BookingException, Booking>>
    {
        public async Task<Either<BookingException, Booking>> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
        {
            var existingBooking = await bookingRepository.GetByCustomerIdAsync(request.CustomerId, cancellationToken);

            return await existingBooking.MatchAsync(
                b => new BookingAlreadyExistException(b.Id),
                () => CheckOptions(request.Options, cancellationToken)
                .BindAsync(_ => CreateEntity(request, cancellationToken)));
  
        }

        private async Task<Either<BookingException, Unit>> CheckOptions(
        IReadOnlyList<Guid> options,
        CancellationToken cancellationToken)
        {
            var entities = await optionRepository.GetByIdsAsync(
                options.Select(x => new OptionId(x)).ToList(),
                cancellationToken);

            var missingOptions = options.Where(x => entities.All(y => y.Id.Value != x)).ToList();

            return missingOptions.Any()
                ? new BookingOptionsNotFoundException(BookingId.Empty(), missingOptions)
                : Unit.Default;
        }
        private async Task<Either<BookingException, Booking>> CreateEntity(CreateBookingCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var bookingId = BookingId.New();

                var options = request.Options
                    .Select(x => BookingOption.New(new OptionId(x), bookingId))
                    .ToArray();

                var booking = await bookingRepository.AddAsync(
                    Booking.New(bookingId, request.CustomerId, request.RoomId, request.CheckIn, request.CheckOut, options), cancellationToken);

                
                return booking;
            }
            catch (Exception exception)
            {
                return  new UnhandledBookingException(BookingId.Empty(), exception);
            }
        }
    }


}
