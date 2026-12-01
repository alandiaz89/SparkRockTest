using RestSharp;
using EventHub.UiTests.Http;
using EventHub.UiTests.Models.Events;

namespace EventHub.UiTests.Services
{
    public sealed class EventsService(ApiClient api)
    {
        public Task<RestResponse<EventResponse>> CreateEvent(CreateEventRequest request) => api.Post<EventResponse>("events", request);
        public Task<RestResponse> DeleteEvent(int id) => api.Delete($"events/{id}");
    }
}