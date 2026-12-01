using Microsoft.Playwright;

namespace EventHub.UiTests.Elements
{
    public sealed class EventsElements(IPage page)
    {
        public NavigationElements Navigation { get; } = new(page);
        public EventCardElements EventCards { get; } = new(page);

        public ILocator Heading => page.GetByRole(AriaRole.Heading, new() { Name = "Upcoming Events" });
        public ILocator SearchInput => page.GetByPlaceholder("Search events, venues…");

        // The two selects have no label, id or test id; they are told apart by their default option.
        public ILocator CategoryFilter => page.GetByRole(AriaRole.Combobox)
            .Filter(new() { Has = page.GetByRole(AriaRole.Option, new() { Name = "All Categories" }) });
        public ILocator CityFilter => page.GetByRole(AriaRole.Combobox)
            .Filter(new() { Has = page.GetByRole(AriaRole.Option, new() { Name = "All Cities" }) });

        public ILocator ClearFiltersButton => page.GetByRole(AriaRole.Button, new() { Name = "Clear filters" });
        public ILocator AddNewEventButton => page.GetByRole(AriaRole.Button, new() { Name = "Add New Event" });

        public ILocator ClientEventBookNowLink => EventCards.BookNowOf(EventCards.Cards.First);

        public ILocator NoEventsHeading => page.GetByRole(AriaRole.Heading, new() { Name = "No events found" });
        public ILocator NoEventsMessage => page.GetByText("Try adjusting your filters or search terms");
    }
}
