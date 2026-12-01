using Microsoft.Playwright;

namespace EventHub.UiTests.Elements
{
    public sealed class BookingsElements(IPage page)
    {
        public NavigationElements Navigation { get; } = new(page);

        public ILocator Heading => page.GetByRole(AriaRole.Heading, new() { Name = "My Bookings" });
        public ILocator ClearAllBookingsButton => page.GetByRole(AriaRole.Button, new() { Name = "Clear all bookings" });
        public ILocator ClearAllHint => page.GetByText("Do this often for clean test data.");

        public ILocator EmptyStateHeading => page.GetByRole(AriaRole.Heading, new() { Name = "No bookings yet" });
        public ILocator EmptyStateMessage => page.GetByText("You haven't booked any events yet");
        public ILocator BookingCards => page.GetByTestId("booking-card");

        public ILocator BookingCardByTitle(string title) =>
            BookingCards.Filter(new() { Has = page.GetByRole(AriaRole.Heading, new() { Name = title, Exact = true }) });

        public ILocator CancelButtonOf(ILocator card) => card.GetByTestId("cancel-booking-btn");

        public ILocator CancelDialog => page.GetByRole(AriaRole.Dialog);
        public ILocator ConfirmCancelButton => CancelDialog.GetByRole(AriaRole.Button, new() { Name = "Yes, cancel it" });

        public ILocator BrowseEventsButton => page.GetByRole(AriaRole.Button, new() { Name = "Browse Events" });
    }
}
