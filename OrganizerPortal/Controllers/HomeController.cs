using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using OrganizerPortal.Models;
using OrganizerPortal.Services;

namespace OrganizerPortal.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly OrganizerWebService _organizerService;

        public HomeController(OrganizerWebService organizerService)
        {
            _organizerService = organizerService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var myEvents = await _organizerService.GetMyEventsAsync(userId);
            return View(myEvents);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult AddEvent()
        {
            return View(new EventViewModel { EventDate = DateTime.Now, IsPublic = false });
        }

        [HttpPost]
        public async Task<IActionResult> AddEvent(EventViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.OrganizerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var success = await _organizerService.CreateEventAsync(model);

                if (success) return RedirectToAction("Index");

                ModelState.AddModelError("", "Failed to save event to KMC API.");
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var eventToEdit = await _organizerService.GetEventByIdAsync(id);
            if (eventToEdit == null)
            {
                return NotFound();
            }
            return View(eventToEdit);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EventViewModel model)
        {
            if (ModelState.IsValid)
            {
                var success = await _organizerService.UpdateEventAsync(model);
                if (success)
                {
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError(string.Empty, "The API refused to save the changes.");
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _organizerService.DeleteEventAsync(id);
            if (success)
            {
                TempData["Success"] = "Event deleted successfully.";
            }
            else
            {
                TempData["Error"] = "Unable to delete the event.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}