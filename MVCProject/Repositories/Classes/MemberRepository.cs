using Microsoft.EntityFrameworkCore;
using MVCProject.Contexts;
using MVCProject.Entities;
using MVCProject.Repositories.Interfaces;
using MVCProject.ViewModels.Members;
using System.Linq;


namespace MVCProject.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbcontext;
        public MemberRepository(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
            return await _dbcontext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetMemberByIdAsync(int id, DateTime now, CancellationToken ct = default)
        {
            return await _dbcontext.Members.AsNoTracking()
               .Include(m => m.MemberSubscriptions
                .Where(ms => ms.EndDate > now)
                .OrderBy(ms=>ms.StartDate)
                .Take(1))
               .ThenInclude(ms => ms.Plan)
               .FirstOrDefaultAsync(m => m.Id == id, ct);
        }
    }
}
