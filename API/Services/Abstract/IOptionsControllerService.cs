using Api.Dtos;
using LanguageExt;

namespace API.Services.Abstract
{
    public interface IOptionsControllerService
    {
        Task<Option<OptionDto>> Get(Guid id, CancellationToken cancellationToken);
    }
}

