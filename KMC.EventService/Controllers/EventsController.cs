using AutoMapper;
using KMC.EventService.DTOs;
using KMC.EventService.Model;
using KMC.EventService.Services;
using KMC.EventService.Data; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KMC.EventService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _context; 

        
        public EventsController(ApplicationDbContext context, IEventService eventService, IMapper mapper)
        {
            _context = context;
            _eventService = eventService;
            _mapper = mapper;
        }

        // GET: api/Events
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Event>>> GetEvents(
            [FromQuery] bool onlyPublic = false,
            [FromQuery] string? category = null,
            [FromQuery] DateTime? date = null)
        {
            var query = _context.Events.AsQueryable();

            if (onlyPublic)
                query = query.Where(e => e.IsPublic);

            if (!string.IsNullOrEmpty(category))
                query = query.Where(e => e.Category == category);

            if (date.HasValue)
            {
                var searchDate = date.Value.Date;
                query = query.Where(e => e.EventDate.Date == searchDate);
            }

            return await query.ToListAsync();
        }

        // GET: api/Events/search
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<EventReadDto>>> SearchEvents([FromQuery] string? category, [FromQuery] DateTime? date)
        {
            var events = await _eventService.SearchEventsAsync(category, date);
            return Ok(_mapper.Map<IEnumerable<EventReadDto>>(events));
        }

        // GET: api/Events/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EventReadDto>> GetEvent(int id)
        {
            var eventItem = await _eventService.GetEventByIdAsync(id);
            if (eventItem == null) return NotFound();

            return Ok(_mapper.Map<EventReadDto>(eventItem));
        }

        // POST: api/Events
        [HttpPost]
        public async Task<ActionResult<EventReadDto>> PostEvent(EventCreateDto eventCreateDto)
        {
            var eventModel = _mapper.Map<Event>(eventCreateDto);

            if (string.IsNullOrEmpty(eventModel.Status))
            {
                eventModel.Status = "Published";
            }

            await _eventService.CreateEventAsync(eventModel);

            var eventReadDto = _mapper.Map<EventReadDto>(eventModel);
            return CreatedAtAction(nameof(GetEvent), new { id = eventReadDto.Id }, eventReadDto);
        }

        // PUT: api/Events/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEvent(int id, EventReadDto eventUpdateDto)
        {
            if (id != eventUpdateDto.Id) return BadRequest("ID mismatch");

            var existingEvent = await _eventService.GetEventByIdAsync(id);
            if (existingEvent == null) return NotFound();

            _mapper.Map(eventUpdateDto, existingEvent);

            await _eventService.UpdateEventAsync(existingEvent);
            return NoContent();
        }

        // DELETE: api/Events/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var eventFromDb = await _eventService.GetEventByIdAsync(id);
            if (eventFromDb == null) return NotFound();

            await _eventService.DeleteEventAsync(eventFromDb);
            return NoContent();
        }
    }
}