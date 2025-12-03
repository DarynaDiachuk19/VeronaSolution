using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Entities.Bookings.Exceptions;
using Domain.Bookings;
using Domain.Customers;
using Domain.Options;
using Domain.Rooms;
using LanguageExt;
using LanguageExt.ClassInstances;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unit = LanguageExt.Unit;

namespace Application.Entities.Bookings.Commands
{
    public record UpdateBookingCommand : IRequest<Either<BookingException, Booking>>
    {
        public required Guid BookingId { get; set; }
        public required CustomerId CustomerId { get; init; }
        public required RoomId RoomId { get; init; }
        public required DateTime CheckIn { get; init; }
        public required DateTime CheckOut { get; init; }
        public required IReadOnlyList<Guid> Options { get; init; }
    }

    public class UpdateBookingCommandHandler(
    IBookingRepository bookingRepository, 
    IOptionRepository optionRepository, 
    IBookingQueries bookingQueries,
    IBookingOptionRepository bookingOptionRepository) : IRequestHandler<UpdateBookingCommand, Either<BookingException, Booking>>
    {
        public async Task<Either<BookingException, Booking>> Handle(
            UpdateBookingCommand request,
            CancellationToken cancellationToken)
        {
            var bookingId = new BookingId(request.BookingId);

            var booking = await bookingQueries.GetByIdAsync(bookingId, cancellationToken);
            return await booking.MatchAsync(
                b => CheckDuplicates(b.Id, request.CustomerId, cancellationToken)
                .BindAsync(_ => CheckOptions(request.Options, cancellationToken)
                    .BindAsync(_ => UpdateEntity(request, b, cancellationToken)
                    )),
                () => new BookingNotFoundException(bookingId));
        }

        private async Task<Either<BookingException, Booking>> HandleAsync(
             UpdateBookingCommand request,
             CancellationToken cancellationToken)
         {
             var optionsIds = request.Options.Select(x => new OptionId(x)).ToList();
             var bookingId = new BookingId(request.BookingId);

             var booking = await bookingQueries.GetByIdAsync(bookingId, cancellationToken);
             return await booking.MatchAsync(
                 b => CheckDuplicates(b.Id, request.CustomerId, cancellationToken)
                     .BindAsync(_ => CheckOptions(request.Options, cancellationToken)
                         .BindAsync(_ => UpdateEntity(request, b, cancellationToken)
                             .BindAsync(updatedBooking => UpdateOptionsAssignments(updatedBooking, optionsIds, cancellationToken)))),
                 () => new BookingNotFoundException(bookingId));
         }

        private async Task<Either<BookingException, Booking>> UpdateOptionsAssignments(
        Booking booking,
        IReadOnlyList<OptionId> inputOptionIds,
        CancellationToken cancellationToken)
        {
            try
            {
                var sourceOptions = await bookingOptionRepository.GetByBookingIdAsync(booking.Id, cancellationToken);

                var newOptionsIds = inputOptionIds.Where(ic => sourceOptions.All(sc => sc.OptionId != ic)).ToList();
                var newOptionsBookings = newOptionsIds.Select(c => BookingOption.New(c, booking.Id)).ToList();
                if (newOptionsBookings.Any())
                {
                    await bookingOptionRepository.AddRangeAsync(newOptionsBookings, cancellationToken);
                }

                var unassignedOptions = sourceOptions.Where(sc => inputOptionIds.All(ic => ic != sc.OptionId)).ToList();
                if (unassignedOptions.Any())
                {
                    await bookingOptionRepository.RemoveRangeAsync(unassignedOptions, cancellationToken);
                }

                return booking;
            }
            catch (Exception exception)
            {
                return new UnhandledBookingException(booking.Id, exception);
            }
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

        private async Task<Either<BookingException, Booking>> UpdateEntity(
            UpdateBookingCommand request,
            Booking booking,
            CancellationToken cancellationToken)
        {
            try
            {
                booking.UpdateBooking(request.CustomerId,request.RoomId, request.CheckIn, request.CheckOut);

                return await bookingRepository.UpdateAsync(booking, cancellationToken);
            }
            catch (Exception exception)
            {
                return new UnhandledBookingException(booking.Id, exception);
            }
        }

        private async Task<Either<BookingException, Unit>> CheckDuplicates(
            BookingId currentBookingId,
            CustomerId CustomerId,
            CancellationToken cancellationToken)
        {
            var booking = await bookingRepository.GetByCustomerIdAsync(CustomerId, cancellationToken);

            return booking.Match<Either<BookingException, Unit>>(
                b => b.Id.Equals(currentBookingId) ? Unit.Default : new BookingAlreadyExistException(b.Id),
                () => Unit.Default);
        }
    }
}
