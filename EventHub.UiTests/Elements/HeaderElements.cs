using Microsoft.Playwright;

namespace EventHub.UiTests.Elements
{
    /// <summary>Top navigation bar shown on every authenticated page.</summary>
    public sealed class NavigationElements(IPage page)
    {
        public ILocator Navbar => page.GetByRole(AriaRole.Navigation);
        public ILocator BrandLink => Navbar.GetByRole(AriaRole.Link, new() { Name = "EventHub", Exact = true });
        public ILocator HomeLink => page.GetByTestId("nav-home");
        public ILocator EventsLink => page.GetByTestId("nav-events");
        public ILocator MyBookingsLink => page.GetByTestId("nav-bookings");
        public ILocator ApiDocsLink => Navbar.GetByRole(AriaRole.Link, new() { Name = "API Docs" });
        public ILocator AdminButton => Navbar.GetByRole(AriaRole.Button, new() { Name = "Admin" });
        public ILocator UserEmail => page.GetByTestId("user-email-display");
        public ILocator LogoutButton => page.GetByTestId("logout-btn");
    }
}
