using KMC.EventService.Data;
using KMC.EventService.Model;
using Microsoft.EntityFrameworkCore;

namespace KMC.EventService.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly ApplicationDbContext _context;

        public EventRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Event>> GetAllEventsAsync() => await _context.Events.ToListAsync();

        public async Task<Event> GetByIdAsync(int id) => await _context.Events.FindAsync(id);

        public async Task<Event> GetByIdNoTrackingAsync(int id)
        {
            return await _context.Events.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task AddAsync(Event @event) => await _context.Events.AddAsync(@event);

        public void Update(Event @event)
        {
            _context.Events.Attach(@event);
            _context.Entry(@event).State = EntityState.Modified;
        }

        public async Task<bool> SaveChangesAsync()
        {
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public void Delete(Event @event)
        {
            var local = _context.Events.Local.FirstOrDefault(entry => entry.Id.Equals(@event.Id));
            if (local != null)
            {
                _context.Entry(local).State = EntityState.Detached;
            }
            _context.Events.Remove(@event);
        }

        
        public async Task<IEnumerable<Event>> GetFilteredEventsAsync(bool? onlyPublic, string? organizerId)
        {
            IQueryable<Event> query = _context.Events.AsNoTracking();

            if (onlyPublic == true)
            {
                query = query.Where(e => e.IsPublic == true);
            }

            if (!string.IsNullOrEmpty(organizerId))
            {
                query = query.Where(e => e.OrganizerId == organizerId);
            }

            return await query.ToListAsync();
        }
    }
}