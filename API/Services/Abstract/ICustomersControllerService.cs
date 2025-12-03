using Api.Dtos;
using API.Dtos;
using LanguageExt;

namespace API.Services.Abstract
{
    public interface ICustomersControllerService
    {
        Task<Option<CustomerDto>> Get(Guid id, CancellationToken cancellationToken);
    }
}
