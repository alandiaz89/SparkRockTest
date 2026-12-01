using EventHub.UiTests.Elements;
using Microsoft.Playwright;

namespace EventHub.UiTests.Pages
{
    public sealed class EventsPage(
        EventsElements eventsElements,
        EventCardElements eventCardElements,
        EventDetailsPage eventDetailsPage)
    {
        public ILocator CardByTitle(string title) => eventCardElements.CardByTitle(title);

        public async Task SearchEventAsync(string title)
        {
            await eventsElements.SearchInput.FillAsync(title);
            await eventsElements.SearchInput.PressAsync("Enter");
        }

        public async Task<EventDetailsPage> ClickEventBookNowLinkAsync(string eventName)
        {
            var card = eventCardElements.CardByTitle(eventName);
            await eventCardElements.BookNowOf(card).ClickAsync();
            return eventDetailsPage;
        }
    }
}
