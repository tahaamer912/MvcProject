using System.Linq.Expressions;
using MVCProject.Entities;

namespace MVCProject.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<Membership>
    {
        Task<List<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? predicate=null,CancellationToken ct = default);
    }
}
