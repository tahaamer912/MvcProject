using MVCProject.Entities;
using MVCProject.Repositories.Classes;
using MVCProject.Repositories.Interfaces;
using MVCProject.Services.Interfaces;
using MVCProject.ViewModels.Plans;
using System.Linq;

namespace MVCProject.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepositoty _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepositoty planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            var planViewModels = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            }).OrderBy(p => p.DurationDays);
            return planViewModels;
        }

        public async Task<UpdatePlanViewModel?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                return null;
            }
            if (await HasCurrentMembershipAsync(id, ct))
            {
                return null;
            }
            return  new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
        }

        private async Task<bool> HasCurrentMembershipAsync(int planId, CancellationToken ct = default)
        {
            return await _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);
        }


        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default)
        {

           
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                return false;
            }
            if (await HasCurrentMembershipAsync(id, ct))
            {
                return false;
            }

            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.Description = model.Description;
            plan.UpdatedAt = DateTime.Now;

             return await _planRepository.UpdateAsync(ct) > 0;

           
        }

        public async Task<bool> ToggleActivationAsync(int PlanId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(PlanId, ct);
            if (plan is null || (plan.IsActive && await HasCurrentMembershipAsync(PlanId, ct)))
            {
                return false;
            }

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }
    }
}
