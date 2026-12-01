using EventHub.UiTests.Elements;

namespace EventHub.UiTests.Pages
{
    /// <summary>Wires every page object to its Elements, mirroring <see cref="ElementFixture"/>.</summary>
    public sealed class PageFixture(ElementFixture elements)
    {
        public BookingsPage BookingsPage { get; } = new(elements.BookingsElements);

        public EventDetailsPage EventDetailsPage => _eventDetailsPage ??= new(elements.EventDetailsElements, BookingsPage);
        private EventDetailsPage? _eventDetailsPage;

        public EventsPage EventsPage => _eventsPage ??= new(elements.EventsElements, elements.EventCardElements, EventDetailsPage);
        private EventsPage? _eventsPage;

        public HomePage HomePage => _homePage ??= new(elements.HomeElements, EventsPage);
        private HomePage? _homePage;

        public LoginPage LoginPage => _loginPage ??= new(elements.LoginElements, HomePage);
        private LoginPage? _loginPage;
    }
}
