using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Common.Settings;
using Domain.Bookings;
using Domain.Customers;
using Domain.Options;
using LanguageExt;
using LanguageExt.ClassInstances;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Repository
{
    internal class OptionRepository: IOptionRepository, IOptionQueries
    {
        private readonly ApplicationDbContext _context;
        public OptionRepository(ApplicationDbContext context, ApplicationSettings settings)
        {
            var connectionString = settings.ConnectionStrings.DefaultConnection;
            _context = context;
        }

        public async Task<IReadOnlyList<Option>> GetByIdsAsync(
        IReadOnlyList<OptionId> optionIds,
        CancellationToken cancellationToken)
        {
            return await _context.Options
                .AsNoTracking()
                .Where(x => optionIds.Any(y => y == x.Id))
                .ToListAsync(cancellationToken);
        }
        public async Task<Option<Option>> GetByIdAsync(OptionId id, CancellationToken cancellationToken)
        {
            var entity = await _context.Options
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id.Equals(id), cancellationToken);

            return entity ?? Option<Option>.None;
        }

        public async Task<Option> AddAsync(Option entity, CancellationToken cancellationToken)
        {
            var result = await _context.Options.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return entity;
        }

        public async Task<Option> UpdateAsync(Option entity, CancellationToken cancellationToken)
        {
            _context.Options.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return entity;
        }

        public async Task<Option> DeleteAsync(Option entity, CancellationToken cancellationToken)
        {
            _context.Options.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return entity;
        }
        public async Task<Option<Option>> GetByNameAsync(string name, CancellationToken cancellationToken)
        {
            var entity = await _context.Options
                .AsNoTracking().FirstOrDefaultAsync(x => x.Name == name, cancellationToken);

            return entity ?? Option<Option>.None;
        }

        public async Task<IReadOnlyList<Option>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Options
                .Include(o => o.Bookings)!
                .ThenInclude(x => x.Booking)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
    }
    
    }
