using KMC.EventService.Model;
using KMC.EventService.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KMC.EventService.Services
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _repository;

        public EventService(IEventRepository repository)
        {
            _repository = repository;
        }

        
        public async Task<IEnumerable<Event>> GetFilteredEventsAsync(bool? onlyPublic, string? organizerId)
        {
            return await _repository.GetFilteredEventsAsync(onlyPublic, organizerId);
        }

        public async Task<IEnumerable<Event>> GetVisibleEventsAsync()
        {
            var events = await _repository.GetAllEventsAsync();
            return events.Where(e => e.Status == "Published");
        }

        public async Task<IEnumerable<Event>> SearchEventsAsync(string? category, DateTime? date)
        {
            var events = await _repository.GetAllEventsAsync();
            if (!string.IsNullOrEmpty(category))
            {
                events = events.Where(e => e.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
            }
            if (date.HasValue)
            {
                events = events.Where(e => e.EventDate.Date == date.Value.Date);
            }
            return events;
        }

        public async Task<IEnumerable<Event>> GetEventsByOrganizerAsync(string organizerId)
        {
            return await _repository.GetFilteredEventsAsync(null, organizerId);
        }

        public async Task<Event> GetEventByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task CreateEventAsync(Event @event)
        {
            await _repository.AddAsync(@event);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateEventAsync(Event @event)
        {
            var existingEvent = await _repository.GetByIdNoTrackingAsync(@event.Id);
            if (existingEvent != null)
            {
                _repository.Update(@event);
                await _repository.SaveChangesAsync();
            }
        }

        public async Task DeleteEventAsync(Event eventModel)
        {
            if (eventModel != null)
            {
                _repository.Delete(eventModel);
                await _repository.SaveChangesAsync();
            }
        }
    }
}