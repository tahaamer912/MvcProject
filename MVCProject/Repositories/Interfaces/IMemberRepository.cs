using MVCProject.Entities;
using MVCProject.ViewModels.Members;
using System.Linq.Expressions;

namespace MVCProject.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>

    {
        Task<Member?> GetMemberByIdAsync(int id,DateTime now, CancellationToken ct = default);

        Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default);


        
    }
}
        