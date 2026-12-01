using RestSharp;
using System.Text.Json;

namespace EventHub.UiTests.Http
{
    public sealed record ApiCall(string Method, string Url, int StatusCode, string? RequestBody, string? ResponseBody)
    {
        private const int MaxBodyLength = 2000;

        public static ApiCall From(RestRequest request, RestResponse response, Uri url)
        {
            var isAuth = request.Resource.TrimStart('/').StartsWith("auth", StringComparison.OrdinalIgnoreCase);
            var status = (int)response.StatusCode;
            var requestBody = isAuth ? null : Serialize(request.Parameters.OfType<BodyParameter>().FirstOrDefault()?.Value);
            var responseBody = isAuth && status is >= 200 and < 300 ? null : response.Content;

            return new ApiCall(request.Method.ToString(), url.ToString(), status, Truncate(requestBody), Truncate(responseBody));
        }


        public override string ToString() => 
         "${Method} {Url} -> {StatusCode}"
            + (RequestBody is null ? "" : $"\r\n request: {RequestBody}")
            + (ResponseBody is null ? "" : $"\r\n response: {ResponseBody}");
        private static string? Serialize(object? body) => body is null or string ? body as string : JsonSerializer.Serialize(body, JsonSerializerOptions.Web);

        private static string? Truncate(string? text) => text?.Length > MaxBodyLength ? text[..MaxBodyLength] + "..." : text;
           
    }
}