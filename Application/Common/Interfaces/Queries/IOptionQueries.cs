using Domain.Options;
using LanguageExt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Interfaces.Queries
{
    public interface IOptionQueries
    {
        Task<IReadOnlyList<Option>> GetAllAsync(CancellationToken cancellationToken);
        Task<Option<Option>> GetByIdAsync(OptionId id, CancellationToken cancellationToken);
    }
}
