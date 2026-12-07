using AutoMapper.Execution;
using MVCProject.ViewModels.Members;

namespace MVCProject.Services.Interfaces
{
    public interface IMemberService
    {
        //Get all members
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        //Get member details
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);

        //create member
        Task<bool> CreateMemberAsync(CreatMemberViewModel model, CancellationToken ct = default);

        //Edit member
        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync( int id, UpdateMemberViewModel model, CancellationToken ct = default);
       
        //Delete member
        Task<bool> DeleteMemberAsync(int memberId, CancellationToken ct = default);

        //Get member photo
        Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default); 

    }
}
