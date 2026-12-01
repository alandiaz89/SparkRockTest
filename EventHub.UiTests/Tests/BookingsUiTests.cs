using Allure.NUnit;
using Allure.NUnit.Attributes;
using EventHub.UiTests.Builders;
using EventHub.UiTests.Helpers;
using EventHub.UiTests.Hooks;
using EventHub.UiTests.Models.Events;
using System.Text.RegularExpressions;
using static Microsoft.Playwright.Assertions;

namespace EventHub.UiTests.Tests
{
    [TestFixture]
    [AllureNUnit]
    [AllureSuite("Bookings")]
    [Category("Ui")]
    [Category("Bookings")]
    public sealed class BookingsUiTests : HybridHooks
    {
        private const int Price = 75;
        private const int TotalSeats = 100;
        private const int Tickets = 3;

        [Test]
        [AllureFeature("Booking")]
        [AllureStory("TC-BOOK-01 Book tickets, verify seats and total, then cancel the booking")]
        public async Task Booking_ThreeTickets_ReservesSeatsShowsTotalAndCancelRestoresList()
        {
            var user = await RegisterUser();
            await LoginAs(user);
            var request = new EventBuilder().WithPrice(Price).WithTotalSeats(TotalSeats).Build();
            var created = await CreateEvent(request);

            Assert.Multiple(() =>
            {
                Assert.That((int)created.StatusCode, Is.EqualTo(201));
                Assert.That(created.Data?.Success, Is.True);
                Assert.That(created.Data?.Data?.Id, Is.GreaterThan(0));
            });
            ApiAssert.EventMatches(request, created.Data?.Data);

            var login = Pages.LoginPage;
            var home = await login.LoginSuccessfullyAsync(user.Email, user.Password);
            var events = await home.ClickBrowseEventsLinkAsync();
            await events.SearchEventAsync(request.Title);
            await Expect(events.CardByTitle(request.Title)).ToBeVisibleAsync();

            var details = await events.ClickEventBookNowLinkAsync(request.Title);
            await Expect(Page).ToHaveURLAsync(new Regex($@"/events/{created.Data!.Data!.Id}$"));
            await Expect(details.Title).ToHaveTextAsync(request.Title);

            await Expect(details.DateValue).ToHaveTextAsync(EventDisplay.Date(request.EventDate));
            await Expect(details.TimeValue).ToHaveTextAsync(EventDisplay.Time(request.EventDate));
            await Expect(details.VenueValue).ToHaveTextAsync(request.Venue);
            await Expect(details.CityValue).ToHaveTextAsync(request.City);
            await Expect(details.SeatsValue).ToHaveTextAsync($"{TotalSeats} / {TotalSeats} seats");
            await Expect(details.PriceValue).ToHaveTextAsync($"${Price}");

            // Boundary: the minus button is disabled at the minimum of 1 ticket, so it cannot be clicked.
            await Expect(details.TicketCount).ToHaveTextAsync("1");
            await Expect(details.DecreaseTicketsButton).ToBeDisabledAsync();
            await Expect(details.TicketCount).ToHaveTextAsync("1");

            // Negative: submitting an empty form is rejected and no seats are taken.
            await details.ClickConfirmButtonAsync();
            await Expect(details.BookingConfirmedHeading).ToHaveCountAsync(0);
            await Expect(details.FullNameError).ToBeVisibleAsync();
            await Expect(details.EmailError).ToBeVisibleAsync();
            await Expect(details.PhoneError).ToBeVisibleAsync();
            await Expect(details.SeatsValue).ToHaveTextAsync($"{TotalSeats} / {TotalSeats} seats");

            await details.SelectTicketsAsync(Tickets);
            await details.FillBookingFormAsync("Test Customer", user.Email, "7123456789");
            await Expect(details.TicketCount).ToHaveTextAsync(Tickets.ToString());
            await Expect(details.PriceBreakdown).ToContainTextAsync($"${Price} × {Tickets} ticket");
            await Expect(details.TotalAmount).ToHaveTextAsync($"${Price * Tickets}");

            await details.ClickConfirmButtonAsync();
            await Expect(details.BookingConfirmedHeading).ToBeVisibleAsync();
            await Page.ReloadAsync();
            await Expect(details.SeatsValue).ToHaveTextAsync($"{TotalSeats - Tickets} / {TotalSeats} seats");

            var bookings = await details.ClickMyBookingsAsync();
            var card = bookings.BookingCardByTitle(request.Title);
            await Expect(card).ToBeVisibleAsync();
            await Expect(card).ToContainTextAsync($"${Price * Tickets}");

            await bookings.CancelBookingAsync(request.Title);
            await Expect(card).ToHaveCountAsync(0);
        }
    }
}
