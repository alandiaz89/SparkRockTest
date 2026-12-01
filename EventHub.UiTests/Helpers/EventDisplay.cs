using System.Globalization;

namespace EventHub.UiTests.Helpers
{
    /// <summary>Formats an event date the way the event details page shows it, in the browser's local time zone.</summary>
    public static class EventDisplay
    {
        private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("en-GB");

        public static string Date(DateTimeOffset eventDate) =>
            eventDate.ToLocalTime().ToString("dddd, d MMMM", Culture);

        public static string Time(DateTimeOffset eventDate) =>
            eventDate.ToLocalTime().ToString("hh:mm tt", CultureInfo.InvariantCulture).ToLowerInvariant();
    }
}
