using Microsoft.EntityFrameworkCore;
using MVCProject.Repositories.Interfaces;
using MVCProject.Entities;
using MVCProject.Contexts;
using System.Linq.Expressions;
namespace MVCProject.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
    {
        private readonly GymDbContext _dbcontext;
        public MembershipRepository(GymDbContext dbcontext) : base(dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<List<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<Membership> query = _dbcontext.Memberships.Include(m => m.Member).Include(m => m.Plan);
            if (predicate != null)
            {
                query = query.Where(predicate);
            }
            return await query.OrderBy(m => m.StartDate).ToListAsync(ct);
        }

        public Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return _dbcontext.Memberships
                .Where(m => m.MemberId == memberId && m.EndDate >= now)
                .MaxAsync(m => (DateTime?)m.EndDate, ct);    
        }
    }
}
    