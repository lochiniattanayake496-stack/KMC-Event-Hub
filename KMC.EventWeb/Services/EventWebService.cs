using KMC.EventWeb.Models;
using System.Net.Http.Json;

namespace KMC.EventWeb.Services
{
    public class EventWebService : IEventWebService
    {
        private readonly HttpClient _httpClient;

        public EventWebService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // --- Interface Implementations ---

        public async Task<IEnumerable<EventViewModel>> GetAllEventsAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<IEnumerable<EventViewModel>>("Events?onlyPublic=true")
                       ?? new List<EventViewModel>();
            }
            catch { return new List<EventViewModel>(); }
        }

        
        public async Task<bool> CreateEventAsync(EventViewModel eventModel)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("Events", eventModel);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public async Task<IEnumerable<RegistrationViewModel>> GetAllRegistrationsAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<IEnumerable<RegistrationViewModel>>("Registrations")
                       ?? new List<RegistrationViewModel>();
            }
            catch { return new List<RegistrationViewModel>(); }
        }

        public async Task<IEnumerable<EventViewModel>> SearchEventsAsync(string? category, DateTime? date)
        {
            try
            {
                
                var queryParams = new List<string> { "onlyPublic=true" };

                if (!string.IsNullOrWhiteSpace(category))
                {
                    queryParams.Add($"category={Uri.EscapeDataString(category)}");
                }

                if (date.HasValue)
                {
                    queryParams.Add($"date={date.Value.ToString("yyyy-MM-dd")}");
                }

                
                var queryString = string.Join("&", queryParams);

                
                var url = $"Events?{queryString}";

                return await _httpClient.GetFromJsonAsync<IEnumerable<EventViewModel>>(url)
                       ?? new List<EventViewModel>();
            }
            catch (Exception ex)
            {
                
                System.Diagnostics.Debug.WriteLine($"Search Error: {ex.Message}");
                return new List<EventViewModel>();
            }
        }

        public async Task<IEnumerable<EventViewModel>> GetOrganizerEventsAsync(string organizerId)
        {
            try
            {
               
                return await _httpClient.GetFromJsonAsync<IEnumerable<EventViewModel>>($"Events?organizerId={organizerId}")
                       ?? new List<EventViewModel>();
            }
            catch { return new List<EventViewModel>(); }
        }

        public async Task<bool> RegisterParticipantAsync(RegistrationViewModel registration)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("Registrations", registration);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public async Task<bool> UpdateEventAsync(int id, EventViewModel eventModel)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"Events/{id}", eventModel);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public async Task<bool> DeleteEventAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"Events/{id}");
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }
    }
}