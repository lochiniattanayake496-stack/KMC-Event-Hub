using KMC.EventWeb.Models;
using KMC.EventWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace KMC.EventWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly IEventWebService _eventService;

        public HomeController(IEventWebService eventService)
        {
            _eventService = eventService;
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public async Task<IActionResult> Index(string? category, DateTime? date)
        {
            IEnumerable<EventViewModel> events;

            // 1. Fetch Events based on filters
            if (!string.IsNullOrEmpty(category) || date.HasValue)
            {
                events = await _eventService.SearchEventsAsync(category, date);
            }
            else
            {
                events = await _eventService.GetAllEventsAsync();
            }

            // 2. Fetch all registrations for the tracking table at the bottom
            ViewBag.Registrations = await _eventService.GetAllRegistrationsAsync();

            return View(events);
        }

        [HttpGet]
        public async Task<IActionResult> Register(int id)
        {
            var events = await _eventService.GetAllEventsAsync();
            var selectedEvent = events.FirstOrDefault(e => e.Id == id);

            if (selectedEvent == null) return RedirectToAction("Index");

            ViewBag.EventTitle = selectedEvent.Title;
            return View(new RegistrationViewModel { EventId = id });
        }

        [HttpPost]
        public async Task<IActionResult> ProcessRegistration(RegistrationViewModel model)
        {
            if (!ModelState.IsValid) return View("Register", model);

            var success = await _eventService.RegisterParticipantAsync(model);
            if (success)
            {
                TempData["SuccessMessage"] = "Successfully registered for " + model.ParticipantName;
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Registration service is currently unavailable.");
            return View("Register", model);
        }

        public IActionResult AddEvent() => View();

        [HttpPost]
        public async Task<IActionResult> AddEvent(EventViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var success = await _eventService.CreateEventAsync(model);
            if (success) return RedirectToAction("Index");

            return View(model);
        }

        public async Task<IActionResult> EditEvent(int id)
        {
            var events = await _eventService.GetAllEventsAsync();
            var eventToEdit = events.FirstOrDefault(e => e.Id == id);
            if (eventToEdit == null) return RedirectToAction("Index");
            return View(eventToEdit);
        }

        [HttpPost]
        public async Task<IActionResult> EditEvent(int id, EventViewModel model)
        {
            model.Id = id;

            
            model.IsPublic = true;

            
            ModelState.Remove("OrganizerId");
            ModelState.Remove("Status");

            if (ModelState.IsValid)
            {
                var success = await _eventService.UpdateEventAsync(id, model);
                if (success)
                {
                    TempData["Success"] = "Changes Saved!";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "API rejected the update.");
            }

            return View(model);
        }
        [HttpPost] 
        public async Task<IActionResult> DeleteEvent(int id)
        {
            await _eventService.DeleteEventAsync(id);
            return RedirectToAction("Index"); 
        }
    }
}