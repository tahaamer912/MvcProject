using Microsoft.EntityFrameworkCore;
using MVCProject.Contexts;
using MVCProject.Entities;
using MVCProject.Repositories.Interfaces;
using MVCProject.ViewModels.Members;
using System.Linq;
using System.Linq.Expressions;


namespace MVCProject.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _dbcontext;
        public MemberRepository(GymDbContext dbcontext) : base(dbcontext)
        {
            _dbcontext = dbcontext;
        }


        public async Task<Member?> GetMemberByIdAsync(int id, DateTime now, CancellationToken ct = default)
        {
            return await _dbcontext.Members.AsNoTracking()
               .Include(m => m.MemberSubscriptions
                .Where(ms => ms.EndDate > now)
                .OrderBy(ms => ms.StartDate)
                .Take(1))
               .ThenInclude(ms => ms.Plan)
               .FirstOrDefaultAsync(m => m.Id == id, ct);
        }

    }
}
