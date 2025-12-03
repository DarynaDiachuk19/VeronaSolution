using Api.Dtos;
using LanguageExt;

namespace API.Services.Abstract
{
    public interface IBookingsControllerService
    {
        Task<Option<BookingDto>> Get(Guid id, CancellationToken cancellationToken);
    }
}
