using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Common.Settings;
using Domain.Bookings;
using Domain.Customers;
using LanguageExt;
using LanguageExt.ClassInstances;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Repository
{
    public class CustomerRepository : ICustomerRepository, ICustomerQueries
    {
        private readonly ApplicationDbContext _context;
        public CustomerRepository(ApplicationDbContext context, ApplicationSettings settings)
        {
            var connectionString = settings.ConnectionStrings.DefaultConnection;
            _context = context;
        }

        public async Task<Option<Customer>> GetByIdAsync(CustomerId id, CancellationToken cancellationToken)
        {
            var entity = await _context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id.Equals(id), cancellationToken);

            return entity ?? Option<Customer>.None;
        }

        public async Task<Customer> AddAsync(Customer entity, CancellationToken cancellationToken)
        {
            var result = await _context.Customers.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return entity;
        }

        public async Task<Customer> UpdateAsync(Customer entity, CancellationToken cancellationToken)
        {
            _context.Customers.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return entity;
        }

        public async Task<Customer> DeleteAsync(Customer entity, CancellationToken cancellationToken)
        {
            _context.Customers.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return entity;
        }

        public async Task<Option<Customer>> GetByEmailAsync(string email, CancellationToken cancellationToken)
        {
            var entity = await _context.Customers
                .AsNoTracking().FirstOrDefaultAsync(x => x.Email == email, cancellationToken);

            return entity ?? Option<Customer>.None;
        }

        public async Task<Option<Customer>> GetByPhoneAsync(string phone, CancellationToken cancellationToken)
        {
            var entity = await _context.Customers
                .AsNoTracking().FirstOrDefaultAsync(x => x.Phone == phone, cancellationToken);

            return entity ?? Option<Customer>.None;
        }

        public async Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Customers.ToListAsync(cancellationToken);
        }

       
    }
}
