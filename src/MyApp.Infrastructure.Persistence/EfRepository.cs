using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyApp.Domain.Common;

namespace MyApp.Infrastructure.Persistence
{
    public class EfRepository<TAggregate> where TAggregate : AggregateRoot
    {
        private readonly ApplicationDbContext _db;

        public EfRepository(ApplicationDbContext db) => _db = db;

        public async Task<TAggregate?> GetByIdAsync(Guid id)
            => await _db.Set<TAggregate>().FindAsync(id).AsTask().ConfigureAwait(false);

        public async Task AddAsync(TAggregate aggregate)
        {
            await _db.Set<TAggregate>().AddAsync(aggregate).ConfigureAwait(false);
            await _db.SaveChangesAsync().ConfigureAwait(false);
        }

        public async Task UpdateAsync(TAggregate aggregate)
        {
            _db.Set<TAggregate>().Update(aggregate);
            await _db.SaveChangesAsync().ConfigureAwait(false);
        }

        public async Task DeleteAsync(TAggregate aggregate)
        {
            _db.Set<TAggregate>().Remove(aggregate);
            await _db.SaveChangesAsync().ConfigureAwait(false);
        }

        public async Task<IReadOnlyList<TAggregate>> ListAsync()
            => await _db.Set<TAggregate>().ToListAsync().ConfigureAwait(false);
    }
}
