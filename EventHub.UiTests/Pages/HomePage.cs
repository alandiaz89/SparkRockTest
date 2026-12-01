using EventHub.UiTests.Elements;
using Microsoft.Playwright;

namespace EventHub.UiTests.Pages
{
    public sealed class HomePage(HomeElements homeElements, EventsPage eventsPage)
    {
        public ILocator UserEmail => homeElements.Navigation.UserEmail;
        public ILocator LogoutButton => homeElements.Navigation.LogoutButton;

        public async Task<EventsPage> ClickBrowseEventsLinkAsync()
        {
            await homeElements.BrowseEventsLink.ClickAsync();
            return eventsPage;
        }
    }
}
