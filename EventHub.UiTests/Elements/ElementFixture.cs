using Microsoft.Playwright;

namespace EventHub.UiTests.Elements
{
    public sealed class ElementFixture(IPage page)
    {
        public NavigationElements NavigationElements { get; } = new(page);
        public LoginElements LoginElements { get; } = new(page);
        public HomeElements HomeElements { get; } = new(page);
        public EventsElements EventsElements { get; } = new(page);
        public EventCardElements EventCardElements { get; } = new(page);
        public EventDetailsElements EventDetailsElements { get; } = new(page);
        public BookingsElements BookingsElements { get; } = new(page);
    }
}