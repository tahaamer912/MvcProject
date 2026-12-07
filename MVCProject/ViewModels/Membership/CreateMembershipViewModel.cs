using System.ComponentModel.DataAnnotations;

namespace MVCProject.ViewModels.Membership
{
    public class CreateMembershipViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid plan.")]
        [Display(Name = "Plan")]
        public int PlanId { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid member.")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }
        [Required]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }
    }
}
