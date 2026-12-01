using RestSharp;
using System.Text.Json;

namespace EventHub.UiTests.Http
{
    public static class RestResponseExtensions
    {
        public static T? ReadAs<T>(this RestResponse response) => string.IsNullOrWhiteSpace(response.Content) ? default : JsonSerializer.Deserialize<T>(response.Content, JsonSerializerOptions.Web);
    }
}