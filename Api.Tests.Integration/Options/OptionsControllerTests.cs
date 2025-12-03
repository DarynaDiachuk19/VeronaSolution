using Api.Dtos;
using Domain.Bookings;
using Domain.Options;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Tests.Common;
using TestsData.OptionData;
using Xunit;

namespace Api.Tests.Integration.Options
{
    public class OptionsControllerTests : BaseIntegrationTest, IAsyncLifetime
    {
        private readonly Option _firstTestOption = OptionData.FirstTestOption();
        private readonly Option _secondTestOption = OptionData.SecondTestOption();
        private readonly Option _thirdTestOption = OptionData.ThirdTestOption();

        private const string BaseRoute = "options";
        private readonly string _getRoute;

        public OptionsControllerTests(IntegrationTestWebFactory factory) : base(factory)
        {
            _getRoute = $"{BaseRoute}/{_firstTestOption.Id}";
        }

        [Fact]
        public async Task ShouldGetOptionById()
        {
            // Act
            var response = await Client.GetAsync(_getRoute);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var optionDto = await response.ToResponseModel<OptionDto>();
            optionDto.Id.Should().Be(_firstTestOption.Id.Value);
            optionDto.Name.Should().Be(_firstTestOption.Name);
            optionDto.Description.Should().Be(_firstTestOption.Description);
        }

        [Fact]
        public async Task ShouldCreateOption()
        {
            // Arrange
            var request = new CreateOptionDto(
                Name: _secondTestOption.Name,
                Description: _secondTestOption.Description
            );

            // Act
            var response = await Client.PostAsJsonAsync(BaseRoute, request);

            // Assert
            response.IsSuccessStatusCode.Should().BeTrue();

            var optionDto = await response.ToResponseModel<OptionDto>();
            var optionId = new OptionId(optionDto.Id);

            var dbOption = await Context.Options.FirstAsync(x => x.Id.Equals(optionId));
            dbOption.Name.Should().Be(_secondTestOption.Name);
            dbOption.Description.Should().Be(_secondTestOption.Description);
        }
        
        
       [Fact]
        public async Task ShouldUpdateOption()
        {
            var request = new UpdateOptionDto(
                Id: _firstTestOption.Id.Value,
                Name: "Updated Name",
                Description: "Updated Description",
                IsActive: true
            );

            // Act
            var response = await Client.PutAsJsonAsync($"{BaseRoute}", request);

            // Assert
            response.IsSuccessStatusCode.Should().BeTrue();

            var updatedOptionDto = await response.ToResponseModel<OptionDto>();
            updatedOptionDto.Name.Should().Be("Updated Name");
            updatedOptionDto.Description.Should().Be("Updated Description");

            var optionId = new OptionId(_firstTestOption.Id.Value);

            var optionDb = await Context.Options
                .AsNoTracking()
                .FirstAsync(x => x.Id == optionId);

            optionDb.Name.Should().Be("Updated Name");
            optionDb.Description.Should().Be("Updated Description");
        }



        [Fact]
        public async Task ShouldNotUpdateOptionBecauseDoesNotExist()
        {
            // Arrange
            var request = new UpdateOptionDto(
                Id: _secondTestOption.Id.Value,
                Name: "Some Name",
                Description: "Some Description",
                true
            );

            // Act
            var response = await Client.PutAsJsonAsync(BaseRoute, request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task ShouldDeleteOption()
        {
            // Act
            var response = await Client.DeleteAsync($"{BaseRoute}/{_firstTestOption.Id}");

            // Assert
            response.IsSuccessStatusCode.Should().BeTrue();

            var exists = await Context.Options.AnyAsync(x => x.Id.Equals(_firstTestOption.Id));
            exists.Should().BeFalse();
        }

        [Fact]
        public async Task ShouldNotDeleteOptionBecauseDoesNotExist()
        {
            // Act
            var response = await Client.DeleteAsync($"{BaseRoute}/{Guid.NewGuid()}"); // неіснуюча опція

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task ShouldGetAllOptions()
        {
            // Act
            var response = await Client.GetAsync(BaseRoute);

            // Assert
            response.IsSuccessStatusCode.Should().BeTrue();

            var options = await response.ToResponseModel<List<OptionDto>>();
            options.Should().NotBeNull();
            options.Should().HaveCount(2); // _firstTestOption та _thirdTestOption
            options.Select(o => o.Id).Should().Contain(_firstTestOption.Id.Value);
            options.Select(o => o.Id).Should().Contain(_thirdTestOption.Id.Value);
        }

        [Fact]
        public async Task ShouldNotCreateOptionBecauseNameDuplication()
        {
            // Arrange
            var request = new CreateOptionDto(
                Name: _firstTestOption.Name,
                Description: _firstTestOption.Description
            );

            // Act
            var response = await Client.PostAsJsonAsync(BaseRoute, request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        }

        public async Task InitializeAsync()
        {
            await Context.Options.AddAsync(_firstTestOption);
            await Context.Options.AddAsync(_thirdTestOption);
            await Context.SaveChangesAsync();

        }

        public async Task DisposeAsync()
        {
            Context.Options.RemoveRange(Context.Options);
            await Context.SaveChangesAsync();
        }
    }
}
