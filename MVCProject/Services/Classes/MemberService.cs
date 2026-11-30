using AutoMapper;
using MVCProject.Repositories.Interfaces;
using MVCProject.Services.Interfaces;
using MVCProject.ViewModels.Members;

namespace MVCProject.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        public MemberService(IMemberRepository memberRepository,IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);
            var viewModels = _mapper.Map<IEnumerable<MemberViewModel>>(members);
            //var memberViewModels = members.Select(m => new MemberViewModel
            //{
            //    Id = m.Id,
            //    Name = m.Name,
            //    Email = m.Email,
            //    Phone = m.Phone,
            //    Gender = m.Gender.ToString()
            //});
            return viewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var member = await _memberRepository.GetMemberByIdAsync(id,now, ct);
            if (member is null)
            {
                return null;
            }
            var viewModel = _mapper.Map<MemberDetailsViewModel>(member);
            var membership = member.MemberSubscriptions.FirstOrDefault();
            if (membership is not null)
                viewModel.MembershipStatus = membership.Status;
            return viewModel;



            //Id = member.Id,
            //Name = member.Name,
            //Email = member.Email,
            //Phone = member.Phone,
            //Gender = member.Gender.ToString(),
            //DateOfBirth = member.DateOfBirth.ToString(),
            //Address =  $"{member.Address.BuildingNumber} {member.Address.Street}, {member.Address.City}",
            //PlanName =membership?.Plan?.Name,
            //MembershipStartDate = membership?.StartDate.ToShortDateString(),
            //MembershipEndDate = membership?.EndDate.ToShortDateString(),
            //MembershipStatus = membership is null? null:
            //membership?.StartDate<= now ? "Active" : "Upcoming"


        }
    }
}
