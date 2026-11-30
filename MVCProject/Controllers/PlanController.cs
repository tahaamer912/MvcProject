using Microsoft.AspNetCore.Mvc;
using MVCProject.Repositories.Interfaces;
using MVCProject.Repositories.Classes;
using MVCProject.Entities;
using MVCProject.Services.Interfaces;
using MVCProject.Services.Classes;
using MVCProject.Contexts;
using MVCProject.ViewModels.Plans;

namespace MVCProject.Controllers;

public class PlanController : Controller
{
    private readonly IPlanService _planService;

    public PlanController(IPlanService planService)
    {
        _planService = planService;

    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var planViewModels = await _planService.GetAllPlansAsync(ct);
        return View(planViewModels);

    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var planViewModel = await _planService.GetPlanByIdAsync(id, ct);
        if (planViewModel is null)
        {
            TempData["ErrorMessage"] = "This plan can not be edited.";
            return RedirectToAction(nameof(Index));
        }

        return View(planViewModel);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel Updatedplan, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(Updatedplan);
        }
        var result = await _planService.UpdatePlanAsync(id, Updatedplan, ct);
        if (result)
        {
            TempData["SuccessMessage"] = "Plan updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        else
        {
            ModelState.AddModelError(string.Empty, "Failed to update the plan. Please try again.");
            return View(Updatedplan);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task <IActionResult> ToggleStatus(int id, CancellationToken ct)
    {
        var result= await _planService.ToggleActivationAsync(id, ct);
        if (result)
        {
            TempData["SuccessMessage"] = "Plan status updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        else
        {
            TempData["ErrorMessage"] = "Failed to update the plan status. Please try again.";
        }
        return RedirectToAction(nameof(Index));
    }
}

