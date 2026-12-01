using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace EventHub.UiTests.Elements
{
    public sealed class EventDetailsElements(IPage page)
    {
        public NavigationElements Navigation { get; } = new(page);

        public ILocator LoadingIndicator => page.GetByRole(AriaRole.Status, new() { Name = "Loading" });

        // Event info
        public ILocator BreadcrumbEventsLink => page.GetByRole(AriaRole.Main).GetByRole(AriaRole.Link, new() { Name = "Events", Exact = true });
        public ILocator Title => page.GetByRole(AriaRole.Heading, new() { Level = 1 });
        public ILocator FeaturedNotice => page.GetByText("This is a featured event");
        public ILocator AboutHeading => page.GetByRole(AriaRole.Heading, new() { Name = "About this event" });

        /// <summary>Value paragraph for an info label: "Date", "Time", "Venue", "City", "Available", "Price per ticket".</summary>
        public ILocator InfoValue(string label) =>
            // XPath is a last resort: label and value are sibling paragraphs with no role, label or test id.
            page.GetByText(label, new() { Exact = true }).Locator("xpath=following-sibling::p");

        // Booking form
        public ILocator BookTicketsHeading => page.GetByRole(AriaRole.Heading, new() { Name = "Book Tickets" });
        public ILocator DecreaseTicketsButton => page.GetByRole(AriaRole.Button, new() { Name = "−" });
        // The count span has an id but no role, label or test id.
        public ILocator TicketCount => page.Locator("#ticket-count");
        public ILocator IncreaseTicketsButton => page.GetByRole(AriaRole.Button, new() { Name = "+" });
        public ILocator MaxTicketsHint => page.GetByText(new Regex(@"\(max \d+\)"));
        public ILocator FullNameInput => page.GetByLabel("Full Name");
        public ILocator EmailInput => page.GetByTestId("customer-email");
        public ILocator PhoneInput => page.GetByLabel("Phone Number");
        public ILocator PriceBreakdown => page.GetByText(new Regex(@"× \d+ tickets?"));
        public ILocator TotalAmount =>
            // XPath is a last resort: "Total" and its amount are sibling spans with no role or test id.
            page.GetByText("Total", new() { Exact = true }).Locator("xpath=following-sibling::span");
        public ILocator FullNameError => page.GetByText("Name must be at least 2 chars");
        public ILocator EmailError => page.GetByText("Enter a valid email");
        public ILocator PhoneError => page.GetByText("Enter a valid 10-digit phone");
        public ILocator BookingConfirmedHeading => page.GetByRole(AriaRole.Heading, new() { Name = "Booking Confirmed!" });
        public ILocator ConfirmBookingButton => page.GetByRole(AriaRole.Button, new() { Name = "Confirm Booking" });

        // Not-found state (e.g. /events/99999999)
        public ILocator NotFoundHeading => page.GetByRole(AriaRole.Heading, new() { Name = "Event not found" });
        public ILocator NotFoundMessage => page.GetByText("doesn't exist or has been removed");
        public ILocator NotFoundBrowseEventsButton => page.GetByRole(AriaRole.Button, new() { Name = "Browse Events" });
    }
}
