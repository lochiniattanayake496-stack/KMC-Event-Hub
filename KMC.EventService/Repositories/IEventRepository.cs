using KMC.EventService.Model;

namespace KMC.EventService.Repositories
{
    public interface IEventRepository
    {
        Task<IEnumerable<Event>> GetAllEventsAsync();
        Task<Event> GetByIdAsync(int id);

        
        Task<Event> GetByIdNoTrackingAsync(int id);

        Task AddAsync(Event @event);
        void Update(Event @event);
        void Delete(Event @event);
        Task<bool> SaveChangesAsync();
        Task<IEnumerable<Event>> GetFilteredEventsAsync(bool? onlyPublic, string? organizerId);
    }
}