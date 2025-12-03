using Domain.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories
{
    public interface IOptionRepository
    {
        Task<Option> AddAsync(Option entity, CancellationToken cancellationToken);
        Task<Option<Option>> GetByNameAsync(string name, CancellationToken cancellationToken);
      
        Task<Option> UpdateAsync(Option entity, CancellationToken cancellationToken);
        Task<Option> DeleteAsync(Option entity, CancellationToken cancellationToken);
        Task<IReadOnlyList<Option>> GetByIdsAsync(IReadOnlyList<OptionId> optionIds,CancellationToken cancellationToken);
    }
}
