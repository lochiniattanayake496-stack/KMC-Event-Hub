using AutoMapper;
using KMC.EventService.Model;
using KMC.EventService.DTOs;

namespace KMC.EventService.Profiles
{
    public class EventProfile : Profile
    {
        public EventProfile()
        {
            // Database -> User
            CreateMap<Event, EventReadDto>();

            
            CreateMap<EventCreateDto, Event>();

            // For Updates
            CreateMap<EventReadDto, Event>();
        }
    }
}