using AutoMapper;
using MVCProject.Entities;
using System.Linq.Expressions;

namespace MVCProject.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<Membership>
    {
        Task<List<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? predicate=null,CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now ,CancellationToken ct = default);
    }
}
