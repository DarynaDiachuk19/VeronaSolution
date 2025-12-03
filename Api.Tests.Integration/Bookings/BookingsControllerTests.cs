using Api.Dtos;
using Domain.Bookings;
using Domain.Customers;
using Domain.Options;
using Domain.Rooms;
using FluentAssertions;
using LanguageExt.ClassInstances;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Http.Json;
using Tests.Common;
using TestsData.BookingData;
using TestsData.CustomerData;
using TestsData.OptionData;
using TestsData.RoomData;
using Xunit;

namespace Api.Tests.Integration.Bookings;

/*public class BookingsControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Customer _firstTestCustomer = CustomerData.FirstTestCustomer();
    private readonly Customer _thirdTestCustomer = CustomerData.ThirdTestCustomer();
    private readonly Room _firstTestRoom = RoomData.FirstTestRoom();
    private readonly Option _firstTestOption = OptionData.FirstTestOption();
    private readonly Option _thirdTestOption = OptionData.ThirdTestOption();
    private readonly Booking _firstTestBooking = BookingData.FirstTestBooking();
    private readonly Booking _secondTestBooking = BookingData.SecondTestBooking();
    
    private readonly BookingOption _firstTestBookingOption;

    private const string BaseRoute = "bookings";

    public BookingsControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestBookingOption = BookingData.FirstTestBookingOption(_firstTestBooking.Id, _firstTestOption.Id);
    }

    [Fact]
    public async Task ShouldCreateBooking()
    {
        // Arrange
        var request = new CreateBookingDto(
            CustomerId: _firstTestCustomer.Id.Value,
            RoomId: _firstTestRoom.Id.Value,
            CheckIn: _firstTestBooking.CheckIn,
            CheckOut: _firstTestBooking.CheckOut,
            Options: [_thirdTestOption.Id.Value] 
        );

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var bookingDto = await response.ToResponseModel<BookingDto>();
        var bookingId = new BookingId(bookingDto.Id);

        var dbBookingOptions = await Context.BookingOptions
            .AsNoTracking()
            .Where(bo => bo.BookingId.Equals(bookingId))
            .ToListAsync();

        dbBookingOptions.Select(o => o.OptionId)
            .Should()
            .Contain([_firstTestOption.Id]);
    }

    [Fact]
    public async Task ShouldUpdateBooking()
    {
        // Arrange
        var request = new UpdateBookingDto(
            BookingId: _firstTestBooking.Id.Value,
            CustomerId: _firstTestCustomer.Id.Value,
            RoomId: _firstTestRoom.Id.Value,
            CheckIn: _firstTestBooking.CheckIn,
            CheckOut: _firstTestBooking.CheckOut,
            Options: [_thirdTestOption.Id.Value]);

        
        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var updatedBookingDto = await response.ToResponseModel<BookingDto>();
        var bookingId = new BookingId(updatedBookingDto.Id);

        var bookingDb = await Context.Bookings.AsNoTracking().FirstAsync(x => x.Id.Equals(bookingId));
        bookingDb.CustomerId.Should().Be(_firstTestCustomer.Id.Value);
        bookingDb.RoomId.Should().Be(_firstTestRoom.Id.Value);
        bookingDb.CheckIn.Should().Be(_firstTestBooking.CheckIn);
        bookingDb.CheckOut.Should().Be(_firstTestBooking.CheckOut);

        var assignedOptions = await Context.BookingOptions
            .AsNoTracking()
            .Where(x => x.BookingId.Equals(bookingId))
            .ToListAsync();

        assignedOptions.Should().HaveCount(1);
        assignedOptions.First().OptionId.Should().Be(_thirdTestOption.Id.Value);
    }

    public async Task InitializeAsync()
    {
        await Context.Customers.AddRangeAsync(_firstTestCustomer, _thirdTestCustomer);

        await Context.Rooms.AddAsync(_firstTestRoom);

        await Context.Options.AddRangeAsync(_firstTestOption, _thirdTestOption);

        await Context.Bookings.AddAsync(_firstTestBooking);
        await Context.BookingOptions.AddAsync(_firstTestBookingOption);

        await SaveChangesAsync();
    }


    public async Task DisposeAsync()
    {
        Context.BookingOptions.RemoveRange(Context.BookingOptions);
        Context.Bookings.RemoveRange(Context.Bookings);
        Context.Options.RemoveRange(Context.Options);
        Context.Rooms.RemoveRange(Context.Rooms);
        Context.Customers.RemoveRange(Context.Customers);

        await SaveChangesAsync();
    }
}*/

