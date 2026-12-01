
namespace EventHub.UiTests.Models.Events;

public sealed record EventResponse(bool Success, EventItem? Data, string? Message);
public sealed record EventItem
(
    int Id,
    string Title,
    string? Description,
    string Category,
    string Venue,
    string City,
    DateTimeOffset EventDate,
    string Price,
    int TotalSeats,
    int AvailableSeats,
    string? ImageUrl = null
);

public sealed record Pagination(int Total, int Page, int Limit, int TotalPages);
