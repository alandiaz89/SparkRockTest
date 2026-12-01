using EventHub.UiTests.Elements;
using Microsoft.Playwright;

namespace EventHub.UiTests.Pages
{
    public sealed class EventDetailsPage(EventDetailsElements eventDetailsElements, BookingsPage bookingsPage)
    {
        public ILocator Title => eventDetailsElements.Title;
        public ILocator DateValue => eventDetailsElements.InfoValue("Date");
        public ILocator TimeValue => eventDetailsElements.InfoValue("Time");
        public ILocator VenueValue => eventDetailsElements.InfoValue("Venue");
        public ILocator CityValue => eventDetailsElements.InfoValue("City");
        public ILocator SeatsValue => eventDetailsElements.InfoValue("Available");
        public ILocator PriceValue => eventDetailsElements.InfoValue("Price per ticket");

        public ILocator TicketCount => eventDetailsElements.TicketCount;
        public ILocator DecreaseTicketsButton => eventDetailsElements.DecreaseTicketsButton;
        public ILocator PriceBreakdown => eventDetailsElements.PriceBreakdown;
        public ILocator TotalAmount => eventDetailsElements.TotalAmount;

        public ILocator FullNameError => eventDetailsElements.FullNameError;
        public ILocator EmailError => eventDetailsElements.EmailError;
        public ILocator PhoneError => eventDetailsElements.PhoneError;
        public ILocator BookingConfirmedHeading => eventDetailsElements.BookingConfirmedHeading;

        public async Task ClickDecreaseTicketsAsync()
        {
            await eventDetailsElements.DecreaseTicketsButton.ClickAsync();
        }

        public async Task SelectTicketsAsync(int tickets)
        {
            for (var i = 1; i < tickets; i++)
            {
                await eventDetailsElements.IncreaseTicketsButton.ClickAsync();
            }
        }

        public async Task FillBookingFormAsync(string fullName, string email, string phone)
        {
            await eventDetailsElements.FullNameInput.FillAsync(fullName);
            await eventDetailsElements.EmailInput.FillAsync(email);
            await eventDetailsElements.PhoneInput.FillAsync(phone);
        }

        public async Task ClickConfirmButtonAsync()
        {
            await eventDetailsElements.ConfirmBookingButton.ClickAsync();
        }

        public async Task<BookingsPage> ClickMyBookingsAsync()
        {
            await eventDetailsElements.Navigation.MyBookingsLink.ClickAsync();
            return bookingsPage;
        }
    }
}
