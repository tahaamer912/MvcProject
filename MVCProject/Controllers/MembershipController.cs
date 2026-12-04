using Microsoft.AspNetCore.Mvc;
using MVCProject.Services.Interfaces;

namespace MVCProject.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMemberShipService _membershipService;

        public MembershipController(IMemberShipService membershipService)
        {
            _membershipService = membershipService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _membershipService.GetAllMemnbershipsAsync(ct);
            return View(memberships);
        }

    }
}
 