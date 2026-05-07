using KMC.EventWeb.Models;

namespace KMC.EventWeb.Services
{
    public interface IEventWebService
    {
        Task<IEnumerable<EventViewModel>> GetAllEventsAsync();

        
        Task<IEnumerable<RegistrationViewModel>> GetAllRegistrationsAsync();

        Task<IEnumerable<EventViewModel>> SearchEventsAsync(string? category, DateTime? date);

        Task<IEnumerable<EventViewModel>> GetOrganizerEventsAsync(string organizerId);

        Task<bool> RegisterParticipantAsync(RegistrationViewModel registration);

        Task<bool> CreateEventAsync(EventViewModel eventModel);

        Task<bool> UpdateEventAsync(int id, EventViewModel eventModel);

        Task<bool> DeleteEventAsync(int id);
    }
}