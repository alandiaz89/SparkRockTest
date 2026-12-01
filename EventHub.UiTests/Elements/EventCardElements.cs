using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace EventHub.UiTests.Elements
{
    /// <summary>Event card list shared by the homepage (featured) and the events page.</summary>
    public sealed class EventCardElements(IPage page)
    {
        public ILocator Cards => page.GetByTestId("event-card");

        public ILocator CardByTitle(string title) =>
            Cards.Filter(new() { Has = page.GetByRole(AriaRole.Heading, new() { Name = title, Exact = true }) });

        public ILocator TitleOf(ILocator card) => card.GetByRole(AriaRole.Heading, new() { Level = 3 });
        public ILocator BookNowOf(ILocator card) => card.GetByTestId("book-now-btn");
        public ILocator PriceOf(ILocator card) => card.GetByText(new Regex(@"^\$[\d,]+$"));
        public ILocator SeatsOf(ILocator card) => card.GetByText(new Regex(@"\d+ seats (left!|available)"));
        public ILocator FeaturedBadgeOf(ILocator card) => card.GetByText("Featured", new() { Exact = true });
    }
}
