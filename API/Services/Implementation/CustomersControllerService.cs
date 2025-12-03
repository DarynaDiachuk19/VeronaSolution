using Api.Dtos;
using API.Dtos;
using API.Services.Abstract;
using Application.Common.Interfaces.Queries;
using Domain.Customers;
using Domain.Options;
using LanguageExt;

namespace API.Services.Implementation
{
    public class CustomersControllerService(ICustomerQueries customerQueries) : ICustomersControllerService
    {
        public async Task<Option<CustomerDto>> Get(Guid id, CancellationToken cancellationToken)
        {
            var entity = await customerQueries.GetByIdAsync(new CustomerId(id), cancellationToken);

            return entity.Match(
                r => CustomerDto.FromDomainModel(r),
                () => Option<CustomerDto>.None);
        }
    }
}
