using Microsoft.AspNetCore.Mvc;
using KMC.EventService.Data;
using KMC.EventService.Model;
using Microsoft.EntityFrameworkCore;

namespace KMC.EventService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RegistrationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> RegisterForEvent(Registration registration)
        {
            var eventExists = await _context.Events.AnyAsync(e => e.Id == registration.EventId);
            if (!eventExists) return NotFound("Event not found.");

            _context.Registrations.Add(registration);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Successfully registered!" });
        }

        
        [HttpGet]
        public async Task<IActionResult> GetAllRegistrations()
        {
            var registrations = await _context.Registrations
                .Include(r => r.Event)
                .Select(r => new {
                    r.Id,
                    r.ParticipantName,
                    r.ParticipantEmail,
                    EventName = r.Event != null ? r.Event.Title : "Unknown Event"
                })
                .ToListAsync();

            return Ok(registrations);
        }

        [HttpGet("event/{eventId}")]
        public async Task<ActionResult<IEnumerable<Registration>>> GetRegistrationsForEvent(int eventId)
        {
            return await _context.Registrations.Where(r => r.EventId == eventId).ToListAsync();
        }
    }
}