using MVCProject.ViewModels.Membership;

namespace MVCProject.Services.Interfaces
{
    public interface IMemberShipService
    {
     Task<IEnumerable<MembershipViewModel>> GetAllMemnbershipsAsync(CancellationToken ct = default);
     Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default);
     Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropdownAsync(CancellationToken ct = default);
      Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropdownAsync(CancellationToken ct = default);
       Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default);



    }
}
