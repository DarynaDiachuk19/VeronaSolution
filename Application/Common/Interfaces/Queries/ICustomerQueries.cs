using Domain.Customers;
using LanguageExt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Interfaces.Queries
{
    public interface ICustomerQueries
    {
        Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken cancellationToken);
        Task<Option<Customer>> GetByIdAsync(CustomerId id, CancellationToken cancellationToken);
    }
}
