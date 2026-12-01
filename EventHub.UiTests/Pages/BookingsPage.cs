using EventHub.UiTests.Elements;
using Microsoft.Playwright;

namespace EventHub.UiTests.Pages
{
    public sealed class BookingsPage(BookingsElements bookingsElements)
    {
        public ILocator BookingCardByTitle(string title) => bookingsElements.BookingCardByTitle(title);

        public async Task ClickCancelAsync(string eventTitle)
        {
            var card = bookingsElements.BookingCardByTitle(eventTitle);
            await bookingsElements.CancelButtonOf(card).ClickAsync();
        }

        public async Task ConfirmCancellationAsync()
        {
            await bookingsElements.ConfirmCancelButton.ClickAsync();
        }

        public async Task CancelBookingAsync(string eventTitle)
        {
            await ClickCancelAsync(eventTitle);
            await ConfirmCancellationAsync();
        }
    }
}
