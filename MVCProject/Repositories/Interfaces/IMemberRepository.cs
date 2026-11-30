using MVCProject.Entities;
using MVCProject.ViewModels.Members;

namespace MVCProject.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);
        Task<Member?> GetMemberByIdAsync(int id,DateTime now, CancellationToken ct = default);
    }
}
        