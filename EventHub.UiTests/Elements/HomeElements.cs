using Microsoft.Playwright;

namespace EventHub.UiTests.Elements
{
    public sealed class HomeElements(IPage page)
    {
        public NavigationElements Navigation { get; } = new(page);
        public EventCardElements EventCards { get; } = new(page);

        public ILocator HeroHeading => page.GetByRole(AriaRole.Heading, new() { Level = 1 });
        public ILocator BrowseEventsLink => page.GetByRole(AriaRole.Link, new() { Name = "Browse Events →" });
        public ILocator HeroMyBookingsButton => page.GetByRole(AriaRole.Button, new() { Name = "My Bookings" });
        public ILocator FeaturedEventsHeading => page.GetByRole(AriaRole.Heading, new() { Name = "Featured Events" });
        public ILocator ViewAllLink => page.GetByRole(AriaRole.Link, new() { Name = "View all →" });
        public ILocator ExploreAllEventsButton => page.GetByRole(AriaRole.Button, new() { Name = "Explore All Events" });
    }
}
