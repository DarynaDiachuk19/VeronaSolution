using Api.Dtos;
using Domain.Customers;
using Domain.Options;
using Domain.Rooms;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Tests.Common;
using TestsData.RoomData;
using Xunit;

namespace Api.Tests.Integration.Rooms
{
    public class RoomsControllerTests : BaseIntegrationTest, IAsyncLifetime
    {
        private readonly Room _firstTestRoom = RoomData.FirstTestRoom();
        private readonly Room _secondTestRoom = RoomData.SecondTestRoom();
        private readonly Room _thirdTestRoom = RoomData.ThirdTestRoom();

        private const string BaseRoute = "rooms";
        private readonly string _getRoute;

        public RoomsControllerTests(IntegrationTestWebFactory factory) : base(factory)
        {
            _getRoute = $"{BaseRoute}/{_firstTestRoom.Id}";
        }

        [Fact]
        public async Task ShouldGetRoomById()
        {
            var response = await Client.GetAsync(_getRoute);
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var roomDto = await response.ToResponseModel<RoomDto>();
            roomDto.Id.Should().Be(_firstTestRoom.Id.Value);
            roomDto.Number.Should().Be(_firstTestRoom.Number);
            roomDto.RoomType.Should().Be(_firstTestRoom.RoomType.ToString());
            roomDto.Capacity.Should().Be(_firstTestRoom.Capacity);
            roomDto.PricePerNight.Should().Be(_firstTestRoom.PricePerNight);
            roomDto.Description.Should().Be(_firstTestRoom.Description);
            roomDto.IsAvailable.Should().Be(_firstTestRoom.IsAvailable);
            roomDto.ImgUrl.Should().Be(_firstTestRoom.ImgUrl);
        }

        [Fact]
        public async Task ShouldGetAllRooms()
        {
            var response = await Client.GetAsync(BaseRoute);
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var rooms = await response.ToResponseModel<List<RoomDto>>();
            rooms.Should().HaveCount(2);
            rooms.Select(r => r.Id).Should().Contain(_firstTestRoom.Id.Value);
            rooms.Select(r => r.Id).Should().Contain(_thirdTestRoom.Id.Value);
        }

        [Fact]
        public async Task ShouldCreateRoom()
        {
            var request = new CreateRoomDto(
                Number: _secondTestRoom.Number,
                RoomType: _secondTestRoom.RoomType.ToString(),
                Capacity: _secondTestRoom.Capacity,
                PricePerNight: _secondTestRoom.PricePerNight,
                Description: _secondTestRoom.Description,
                IsAvailable: _secondTestRoom.IsAvailable,
                ImgUrl: _secondTestRoom.ImgUrl
            );

            var response = await Client.PostAsJsonAsync(BaseRoute, request);
            response.IsSuccessStatusCode.Should().BeTrue();

            var roomDto = await response.ToResponseModel<RoomDto>();
            var roomId = new RoomId(roomDto.Id);

            var dbRoom = await Context.Rooms.FirstAsync(x => x.Id.Equals(roomId));
            dbRoom.Number.Should().Be(_secondTestRoom.Number);
            dbRoom.RoomType.Should().Be(_secondTestRoom.RoomType);
            dbRoom.Capacity.Should().Be(_secondTestRoom.Capacity);
            dbRoom.PricePerNight.Should().Be(_secondTestRoom.PricePerNight);
            dbRoom.Description.Should().Be(_secondTestRoom.Description);
            dbRoom.IsAvailable.Should().Be(_secondTestRoom.IsAvailable);
            dbRoom.ImgUrl.Should().Be(_secondTestRoom.ImgUrl);
        }


        [Fact]
        public async Task ShouldNotCreateRoomBecauseNumberDuplication()
        {
            var request = new CreateRoomDto(
                Number: _firstTestRoom.Number,
                RoomType: _firstTestRoom.RoomType.ToString(),
                Capacity: _firstTestRoom.Capacity,
                PricePerNight: 5767,
                Description: _firstTestRoom.Description,
                IsAvailable: true,
                ImgUrl: _firstTestRoom.ImgUrl
            );
            

            var response = await Client.PostAsJsonAsync(BaseRoute, request);
            
            response.IsSuccessStatusCode.Should().BeFalse();
        }

        [Fact]
        public async Task ShouldNotCreateRoomBecauseInvalidData()
        {
            var request = new CreateRoomDto(
                Number: 56,                  
                RoomType: "vhgvjh",     
                Capacity: -1,                
                PricePerNight: -500,         
                Description: "",
                IsAvailable: true,
                ImgUrl: "ghfj"
            );

            var response = await Client.PostAsJsonAsync(BaseRoute, request);
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task ShouldDeleteRoom()
        {
            var response = await Client.DeleteAsync($"{BaseRoute}/{_firstTestRoom.Id}");
            response.IsSuccessStatusCode.Should().BeTrue();

            var exists = await Context.Rooms.AnyAsync(x => x.Id.Equals(_firstTestRoom.Id));
            exists.Should().BeFalse();
        }

        [Fact]
        public async Task ShouldNotDeleteRoomBecauseDoesNotExist()
        {
            var response = await Client.DeleteAsync($"{BaseRoute}/{Guid.NewGuid()}");
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        public async Task InitializeAsync()
        {
            await Context.Rooms.AddAsync(_firstTestRoom);
            await Context.Rooms.AddAsync(_thirdTestRoom);
            await Context.SaveChangesAsync();
        }

        public async Task DisposeAsync()
        {
            Context.Rooms.RemoveRange(Context.Rooms);
            await Context.SaveChangesAsync();
        }
    }
}
