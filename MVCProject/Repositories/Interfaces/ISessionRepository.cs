using MVCProject.Entities;

namespace MVCProject.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct = default);
        Task<Session?> GetByIdWithTrainerAsync(int id, CancellationToken ct = default);
        Task<bool> HasTrainerOverlapAsync(int trainerId, DateTime startDate, DateTime endDate, int? excludeSessionId = null, CancellationToken ct = default);
    }
}
