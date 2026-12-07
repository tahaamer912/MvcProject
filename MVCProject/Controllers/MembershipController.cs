using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVCProject.Services.Interfaces;
using MVCProject.ViewModels.Membership;

namespace MVCProject.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMemberShipService _membershipService;

        public MembershipController(IMemberShipService membershipService)
        {
            _membershipService = membershipService;
        }
        #region Index
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _membershipService.GetAllMemnbershipsAsync(ct);
            return View(memberships);
        }
        #endregion

        #region Create 
        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
        {
            await PopulateDropdownsAsync(ct);
          
            return View( new CreateMembershipViewModel{ MemberId = memberId?? 0, StartDate = DateTime.Now });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _membershipService.CreateMembershipAsync(model, ct);
                if (result)
                {
                  TempData["SuccessMessage"] = "Membership created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                 ModelState.AddModelError(string.Empty, "Failed to create membership. Please check the details and try again.");

            }
            await PopulateDropdownsAsync(ct);

            return View(model);
        }

        private async Task PopulateDropdownsAsync(CancellationToken ct)
        {
          ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropdownAsync(ct),
                "Id", "Name");
           ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropdownAsync(ct),
                "Id", "Name");
        }
        #endregion

        #region Cancel 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel (int memberId, CancellationToken ct)
        {
            var result = await _membershipService.CancelMembershipAsync(memberId, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership canceled successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to cancel membership. Please try again.";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
 