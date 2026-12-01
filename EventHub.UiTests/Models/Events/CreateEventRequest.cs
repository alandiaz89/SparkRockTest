namespace EventHub.UiTests.Models.Events;

public sealed record CreateEventRequest
(
    string Title,
    string? Description,
    string Category,
    string Venue,
    string City,
    DateTimeOffset EventDate,
    string Price,
    int TotalSeats,
    string? ImageUrl = null
)
{
    public Dictionary<string, object> ToPayload() => new()
    {
        { "title", Title },
        { "description", Description ?? string.Empty },
        { "category", Category },
        { "venue", Venue },
        { "city", City },
        { "eventDate", EventDate.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'") }, 
        { "price", Price },
        { "totalSeats", TotalSeats },
        { "imageUrl", ImageUrl ?? string.Empty }
    };
}
