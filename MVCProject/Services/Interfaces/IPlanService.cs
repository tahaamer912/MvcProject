using MVCProject.ViewModels.Plans;
using System.Collections.Generic;


namespace MVCProject.Services.Interfaces;

public interface IPlanService
{
    Task<IEnumerable<PlanViewModel>> GetAllPlansAsync( CancellationToken ct = default);
    Task<UpdatePlanViewModel?> GetPlanByIdAsync(int id, CancellationToken ct = default);
    Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default);
    Task<bool> ToggleActivationAsync(int PlanId, CancellationToken ct = default);
}