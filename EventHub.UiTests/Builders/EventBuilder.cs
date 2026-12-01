using EventHub.UiTests.Helpers;
using EventHub.UiTests.TestData;
using EventHub.UiTests.Models.Events;

namespace EventHub.UiTests.Builders
{
    public sealed class EventBuilder
    {
        private string _title = $"Event.{HelperMethods.RandomId(5)}";
        private string? _description = EventData.Random(EventData.Descriptions);
        private string _category = nameof(EventCategory.Conference);
        private DateTimeOffset _eventDate = DateTimeOffset.UtcNow.AddDays(30);
        private string _venue = EventData.Random(EventData.Venues);
        private string _city = EventData.Random(EventData.Cities);
        private decimal _price = EventData.Random(EventData.Prices);
        private int _totalSeats = EventData.Random(EventData.TotalSeats);

        public EventBuilder WithPrice(decimal price)
        {
            _price = price;
            return this;
        }

        public EventBuilder WithTotalSeats(int totalSeats)
        {
            _totalSeats = totalSeats;
            return this;
        }

        public CreateEventRequest Build() => new(
            _title,
            _description,
            _category,
            _venue,
            _city,
            _eventDate,
            _price.ToString("F2"),
            _totalSeats
        );
    }
}