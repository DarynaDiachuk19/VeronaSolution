using Api.Dtos;
using API.Dtos;
using Domain.Customers;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Tests.Common;
using TestsData.CustomerData;
using Xunit;

namespace Api.Tests.Integration.Customers
{
    public class CustomersControllerTests : BaseIntegrationTest, IAsyncLifetime
    {
        private readonly Customer _firstTestCustomer = CustomerData.FirstTestCustomer();
        private readonly Customer _secondTestCustomer = CustomerData.SecondTestCustomer();
        private readonly Customer _thirdTestCustomer = CustomerData.ThirdTestCustomer();

        private const string BaseRoute = "customers";
        private readonly string _getRoute;

        public CustomersControllerTests(IntegrationTestWebFactory factory) : base(factory)
        {
            _getRoute = $"{BaseRoute}/{_firstTestCustomer.Id}";
        }

        [Fact]
        public async Task ShouldGetCustomerById()
        {
            var response = await Client.GetAsync(_getRoute);
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var customerDto = await response.ToResponseModel<CustomerDto>();
            customerDto.Id.Should().Be(_firstTestCustomer.Id.Value);
            customerDto.Name.Should().Be(_firstTestCustomer.Name);
            customerDto.Email.Should().Be(_firstTestCustomer.Email);
            customerDto.Phone.Should().Be(_firstTestCustomer.Phone);
            customerDto.Notes.Should().Be(_firstTestCustomer.Notes);
        }

        [Fact]
        public async Task ShouldGetAllCustomers()
        {
            var response = await Client.GetAsync(BaseRoute);
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var customers = await response.ToResponseModel<List<CustomerDto>>();
            customers.Should().HaveCount(2); // first + third
        }

        [Fact]
        public async Task ShouldNotCreateCustomerBecauseInvalidData()
        {
            var request = new CreateCustomerDto(
                Name: "",                    
                Email: "3",       
                Phone: "",                   
                Notes: ""
            );

            var response = await Client.PostAsJsonAsync(BaseRoute, request);
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task ShouldCreateCustomer()
        {
            var request = new CreateCustomerDto(
                Name: _secondTestCustomer.Name,
                Email: _secondTestCustomer.Email,
                Phone: _secondTestCustomer.Phone,
                Notes: _secondTestCustomer.Notes
            );

            var response = await Client.PostAsJsonAsync(BaseRoute, request);
            response.IsSuccessStatusCode.Should().BeTrue();

            var customerDto = await response.ToResponseModel<CustomerDto>();
            var customerId = new CustomerId(customerDto.Id);

            var dbCustomer = await Context.Customers.FirstAsync(x => x.Id.Equals(customerId));
            dbCustomer.Name.Should().Be(_secondTestCustomer.Name);
            dbCustomer.Email.Should().Be(_secondTestCustomer.Email);
            dbCustomer.Phone.Should().Be(_secondTestCustomer.Phone);
            dbCustomer.Notes.Should().Be(_secondTestCustomer.Notes);
        }

        [Fact]
        public async Task ShouldUpdateCustomer()
        {
            // Arrange
            var request = new UpdateCustomerDto(
                CustomerId: _firstTestCustomer.Id.Value,
                Name: "Updated Name",
                Email: "updated@mail.com",
                Phone: "111222333",
                Notes: "Updated notes"
            );

            // Act
            var response = await Client.PutAsJsonAsync(BaseRoute, request);

            // Assert
            response.IsSuccessStatusCode.Should().BeTrue();

            var updatedDto = await response.ToResponseModel<CustomerDto>();
            var customerId = new CustomerId(updatedDto.Id);

            var dbCustomer = await Context.Customers
                .AsNoTracking()
                .FirstAsync(x => x.Id.Equals(customerId));

            dbCustomer.Name.Should().Be("Updated Name");
            dbCustomer.Email.Should().Be("updated@mail.com");
            dbCustomer.Phone.Should().Be("111222333");
            dbCustomer.Notes.Should().Be("Updated notes");
        }

        [Fact]
        public async Task ShouldNotCreateCustomerBecauseEmailDuplication()
        {
            
            var request = new CreateCustomerDto(
                Name: "Duplicate Name",
                Email: _firstTestCustomer.Email,
                Phone: "0000000",
                Notes: "Duplicate test"
            );

            var response = await Client.PostAsJsonAsync(BaseRoute, request);
            response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        }

        
        [Fact]
        public async Task ShouldDeleteCustomer()
        {
            // Arrange
            var id = _firstTestCustomer.Id.Value;
            var deleteRoute = $"{BaseRoute}/{id}";

            // Act
            var response = await Client.DeleteAsync(deleteRoute);

            // Assert
            response.IsSuccessStatusCode.Should().BeTrue();

            
            var exists = await Context.Customers
                .AnyAsync(x => x.Id.Equals(_firstTestCustomer.Id));

            exists.Should().BeFalse();
        }

        [Fact]
        public async Task ShouldNotDeleteCustomerBecauseNotFound()
        {
            var id = Guid.NewGuid();
            var deleteRoute = $"{BaseRoute}/{id}";

            // Act
            var response = await Client.DeleteAsync(deleteRoute);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        public async Task InitializeAsync()
        {
            await Context.Customers.AddAsync(_firstTestCustomer);
            await Context.Customers.AddAsync(_thirdTestCustomer);
            await Context.SaveChangesAsync();
        }

        public async Task DisposeAsync()
        {
            Context.Customers.RemoveRange(Context.Customers);
            await Context.SaveChangesAsync();
        }
    }
}
