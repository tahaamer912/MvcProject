using MVCProject.ViewModels.Membership;

namespace MVCProject.Services.Interfaces
{
    public interface IMemberShipService
    {
     Task<IEnumerable<MembershipViewModel>> GetAllMemnbershipsAsync(CancellationToken ct = default);
    }
}
