using Api.Dtos;
using API.Services.Abstract;
using Application.Common.Interfaces.Queries;
using Domain.Options;
using LanguageExt;

namespace API.Services.Implementation
{
    public class OptionsControllerService(IOptionQueries optionQueries) : IOptionsControllerService
    {
        public async Task<Option<OptionDto>> Get(Guid id, CancellationToken cancellationToken)
        {
            var entity = await optionQueries.GetByIdAsync(new OptionId(id), cancellationToken);

            return entity.Match(
                r => OptionDto.FromDomainModel(r),
                () => Option<OptionDto>.None);
        }
    }
}
