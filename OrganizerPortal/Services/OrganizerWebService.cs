using OrganizerPortal.Models;
using System.Net.Http.Json;

namespace OrganizerPortal.Services
{
    public class OrganizerWebService
    {
        private readonly HttpClient _httpClient;

        public OrganizerWebService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<EventViewModel>> GetMyEventsAsync(string organizerId)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<IEnumerable<EventViewModel>>($"api/events?organizerId={organizerId}")
                       ?? new List<EventViewModel>();
            }
            catch { return new List<EventViewModel>(); }
        }

        public async Task<EventViewModel?> GetEventByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<EventViewModel>($"api/events/{id}");
            }
            catch { return null; }
        }

        public async Task<bool> CreateEventAsync(EventViewModel model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/events", model);
            return response.IsSuccessStatusCode;
        }

        
        public async Task<bool> UpdateEventAsync(EventViewModel model)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/events/{model.Id}", model);
            return response.IsSuccessStatusCode;
        }

       
        public async Task<bool> DeleteEventAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/events/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}