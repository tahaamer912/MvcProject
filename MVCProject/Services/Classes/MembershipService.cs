using AutoMapper;
using MVCProject.Entities;
using MVCProject.Repositories.Interfaces;
using MVCProject.Services.Interfaces;
using MVCProject.ViewModels.Membership;

namespace MVCProject.Services.Classes
{
    public class MembershipService : IMemberShipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IPlanRepositoty _planRepository;
        private readonly IMemberRepository memberRepository;
        private readonly IMapper _mapper;

        public MembershipService(IMembershipRepository membershipRepository,
            IPlanRepositoty planRepository,
            IMemberRepository memberRepository,

            IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _planRepository = planRepository;
            this.memberRepository = memberRepository;
            _mapper = mapper;
        }

        public async Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var membership = await _membershipRepository.FirstOrDefaultAsync(m => m.MemberId == memberId && m.EndDate >= now,tracking: true, ct);
            if (membership is null) return false;
            int affected;

            if(membership.StartDate > now)
            {
                affected = await _membershipRepository.DeleteAsync(membership, ct);
              
            }
            else
            {
                membership.EndDate = now;
                membership.UpdatedAt = now;
                affected = await _membershipRepository.UpdateAsync(ct);

            }
            return affected > 0;
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            if (!await memberRepository.AnyAsync(m => m.Id == model.MemberId, ct))
            {
                return false;
            }

            var plan = await _planRepository.GetByIdAsync(model.PlanId, ct);
            if (plan is null || !plan.IsActive)
            {
                return false;
            }

            var now = DateTime.Now;
            var startDate = model.StartDate;
            if (startDate.Date < now.Date)
            {
                return false;
            }
            var latestEndDate = await _membershipRepository.GetLatestEndDateAsync(model.MemberId, now, ct);
            if (latestEndDate.HasValue && startDate.Date <= latestEndDate.Value)
                startDate = latestEndDate.Value;

            var membership = new Membership
            {
                MemberId = model.MemberId,
                PlanId =plan.Id,
                CreatedAt = now,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };

            return await _membershipRepository.AddAsync(membership, ct) > 0;

        }       

        public async Task<IEnumerable<MembershipViewModel>> GetAllMemnbershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(ct: ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);


        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropdownAsync(CancellationToken ct = default)
        {
            var members = await memberRepository.GetAllMembersAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropdownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            plans = plans.Where(p => p.IsActive);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}
        