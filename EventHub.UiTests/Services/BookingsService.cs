using RestSharp;
using EventHub.UiTests.Http;
using EventHub.UiTests.Models.Bookings;

namespace EventHub.UiTests.Services
{
    public sealed class BookingsService(ApiClient api)
    {
        public Task<RestResponse<BookingsResponse>> GetBookings() => api.Get<BookingsResponse>("bookings");
        public Task<RestResponse> CancelBooking(int id) => api.Delete($"bookings/{id}");
    }
}