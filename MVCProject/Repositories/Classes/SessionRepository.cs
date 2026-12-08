using Microsoft.EntityFrameworkCore;
using MVCProject.Contexts;
using MVCProject.Entities;
using MVCProject.Repositories.Interfaces;

namespace MVCProject.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct = default)
        {
            return await _dbContext.Sessions
                .AsNoTracking()
                .Include(s => s.Trainer)
                .OrderBy(s => s.StartDate)
                .ToListAsync(ct);
        }

        public async Task<Session?> GetByIdWithTrainerAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Sessions
                .AsNoTracking()
                .Include(s => s.Trainer)
                .FirstOrDefaultAsync(s => s.Id == id, ct);
        }

        public async Task<bool> HasTrainerOverlapAsync(
            int trainerId,
            DateTime startDate,
            DateTime endDate,
            int? excludeSessionId = null,
            CancellationToken ct = default)
        {
            return await _dbContext.Sessions.AnyAsync(
                s => s.TrainerId == trainerId
                     && (!excludeSessionId.HasValue || s.Id != excludeSessionId.Value)
                     && s.StartDate < endDate
                     && s.EndDate > startDate,
                ct);
        }
    }
}
