using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVCProject.Services.Interfaces;
using MVCProject.ViewModels.Sessions;

namespace MVCProject.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        #region Index
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }
        #endregion

        #region Details
        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }
        #endregion

        #region Create
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            await PopulateTrainersDropdownAsync(ct);

            var tomorrow = DateTime.Today.AddDays(1);
            return View(new CreateSessionViewModel
            {
                Capacity = 15,
                StartDate = tomorrow.AddHours(9),
                EndDate = tomorrow.AddHours(10)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                await PopulateTrainersDropdownAsync(ct, model.TrainerId);
                return View(model);
            }

            var result = await _sessionService.CreateSessionAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty,
                    "Failed to schedule session. Make sure the trainer exists, doesn't have an overlapping session, and the dates and capacity are valid.");
                await PopulateTrainersDropdownAsync(ct, model.TrainerId);
                return View(model);
            }

            TempData["SuccessMessage"] = "Session scheduled successfully.";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionToUpdateAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found or cannot be edited. Only upcoming sessions can be edited.";
                return RedirectToAction(nameof(Index));
            }

            await PopulateTrainersDropdownAsync(ct, session.TrainerId);
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                await PopulateTrainersDropdownAsync(ct, model.TrainerId);
                return View(model);
            }

            var result = await _sessionService.UpdateSessionAsync(id, model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty,
                    "Failed to update session. Make sure the session is upcoming, the trainer exists without overlapping sessions, and the dates are valid.");
                await PopulateTrainersDropdownAsync(ct, model.TrainerId);
                return View(model);
            }

            TempData["SuccessMessage"] = "Session updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }

            if (session.Status == "Ongoing")
            {
                TempData["ErrorMessage"] = "Ongoing sessions cannot be deleted.";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await _sessionService.DeleteSessionAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to delete session. Ongoing sessions cannot be deleted.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Session deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        private async Task PopulateTrainersDropdownAsync(CancellationToken ct, int? selectedTrainerId = null)
        {
            var trainers = await _sessionService.GetTrainersForDropdownAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name", selectedTrainerId);
        }
    }
}
