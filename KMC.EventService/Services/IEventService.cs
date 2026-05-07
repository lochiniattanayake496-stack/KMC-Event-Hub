using System.Collections.Generic;
using System.Threading.Tasks;
using KMC.EventService.Model;

namespace KMC.EventService.Services
{
    public interface IEventService
    {
        Task<IEnumerable<Event>> GetVisibleEventsAsync();
        Task<IEnumerable<Event>> SearchEventsAsync(string? category, DateTime? date);
        Task<IEnumerable<Event>> GetEventsByOrganizerAsync(string organizerId);
        Task<Event> GetEventByIdAsync(int id);
        Task CreateEventAsync(Event @event);
        Task UpdateEventAsync(Event @event); 
        Task DeleteEventAsync(Event eventModel); 
        Task<IEnumerable<Event>> GetFilteredEventsAsync(bool? onlyPublic, string? organizerId);
    }
}