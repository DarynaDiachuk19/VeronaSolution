using Domain.Customers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories
{
    public interface ICustomerRepository
    {
        Task<Customer> AddAsync(Customer entity, CancellationToken cancellationToken);
        Task<Option<Customer>> GetByEmailAsync(string email, CancellationToken cancellationToken);
        Task<Option<Customer>> GetByPhoneAsync(string phone, CancellationToken cancellationToken);
        Task<Customer> UpdateAsync(Customer entity, CancellationToken cancellationToken);
        Task<Customer> DeleteAsync(Customer entity, CancellationToken cancellationToken);
    }
}
