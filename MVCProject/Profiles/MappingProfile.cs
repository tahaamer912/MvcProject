using AutoMapper;
using MVCProject.Entities;
using MVCProject.ViewModels.Members;
namespace MVCProject.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                     .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} {src.Address.Street}, {src.Address.City}"))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src =>
                    src.MemberSubscriptions.Select(subscription =>
                        subscription.Plan == null ? null : subscription.Plan.Name).FirstOrDefault()))
                .ForMember(dest => dest.MembershipStartDate, opt => opt.MapFrom(src =>
                    src.MemberSubscriptions.Any()
                        ? src.MemberSubscriptions.First().StartDate.ToShortDateString()
                        : null))
                .ForMember(dest => dest.MembershipEndDate, opt => opt.MapFrom(src =>
                    src.MemberSubscriptions.Any()
                        ? src.MemberSubscriptions.First().EndDate.ToShortDateString()
                        : null))
                .ForMember(dest => dest.MembershipStatus, opt => opt.MapFrom((src, dest) =>
                {
                    var membership = src.MemberSubscriptions.FirstOrDefault();
                    if (membership is null)
                    {
                        return null;
                    }
                    return membership.StartDate <= DateTime.Now ? "Active" : "Upcoming";
                }));
        }
    }
}
