using EventHub.UiTests.Http;
using RestSharp;
using EventHub.UiTests.Models.Auth;

namespace EventHub.UiTests.Services
{
    public sealed class AuthService(ApiClient api)
    {
        public Task<RestResponse<AuthResponse>> Register(AuthRequest request) => api.Post<AuthResponse>("auth/register", request);
        public Task<RestResponse<AuthResponse>> Login(AuthRequest request) => api.Post<AuthResponse>("auth/login", request);
    }
}