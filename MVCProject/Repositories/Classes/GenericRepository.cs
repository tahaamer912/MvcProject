using Microsoft.EntityFrameworkCore;
using MVCProject.Contexts;
using MVCProject.Entities;
using MVCProject.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVCProject.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly GymDbContext _dbContext;
        protected readonly DbSet<TEntity> Set;
        public GenericRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
            Set = _dbContext.Set<TEntity>();
        }

        public async Task<IEnumerable<TEntity>> GetAllMembersAsync(CancellationToken ct = default)
        {
            return await Set.AsNoTracking().ToListAsync(ct);
        }

        public Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
           return Set.FindAsync([id],ct).AsTask();
        }

        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<TEntity> query = tracking ? Set : Set.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate, ct);
        }
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            Set.Add(entity);
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return await Set.AnyAsync(predicate, ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            Set.Remove(entity);
            return await SaveAsync(ct);
        }




        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"An error occurred while saving changes to the database: {ex.Message}");
                return 0;
            }

        }
    }
}
