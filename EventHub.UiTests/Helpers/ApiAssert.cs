using EventHub.UiTests.Models.Events;

namespace EventHub.UiTests.Helpers
{
    public static class ApiAssert
    {
        public static void EventMatches(CreateEventRequest expected, EventItem? actual)
        {
            Assert.That(actual, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(actual!.Title, Is.EqualTo(expected.Title));
                Assert.That(actual.Description, Is.EqualTo(expected.Description));
                Assert.That(actual.Category, Is.EqualTo(expected.Category));
                Assert.That(actual.Venue, Is.EqualTo(expected.Venue));
                Assert.That(actual.City, Is.EqualTo(expected.City));
                Assert.That(actual.EventDate, Is.EqualTo(expected.EventDate).Within(TimeSpan.FromSeconds(1)));
                Assert.That(decimal.Parse(actual.Price!, System.Globalization.CultureInfo.InvariantCulture), Is.EqualTo(decimal.Parse(expected.Price, System.Globalization.CultureInfo.InvariantCulture)));
                Assert.That(actual.TotalSeats, Is.EqualTo(expected.TotalSeats));
                Assert.That(actual.ImageUrl, Is.EqualTo(expected.ImageUrl));
            });
        }
    }
}