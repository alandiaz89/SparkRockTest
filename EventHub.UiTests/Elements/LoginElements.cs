using Microsoft.Playwright;

namespace EventHub.UiTests.Elements
{
    /// <summary>Locators for the /login page.</summary>
    public sealed class LoginElements(IPage page)
    {
        public ILocator Heading => page.GetByRole(AriaRole.Heading, new() { Name = "Sign in to EventHub" });
        public ILocator Subtitle => page.GetByText("Enter your credentials to continue");

        public ILocator EmailInput => page.GetByLabel("Email");
        public ILocator PasswordInput => page.GetByLabel("Password");
        public ILocator SignInButton => page.GetByRole(AriaRole.Button, new() { Name = "Sign In" });

        // Inline validation messages (shown after an invalid submit; plain <p> elements, no role).
        public ILocator EmailValidationMessage => page.GetByText("Enter a valid email");
        public ILocator PasswordValidationMessage => page.GetByText("Password must be at least 6 characters");

        // Transient toast shown on a rejected login (API 400). Not exposed with a role or test id.
        public ILocator InvalidCredentialsToast => page.GetByText("Invalid email or password");
        public ILocator ToastDismissButton => page.GetByRole(AriaRole.Button, new() { Name = "Dismiss" });

        public ILocator RegisterLink => page.GetByRole(AriaRole.Link, new() { Name = "Register", Exact = true });
        public ILocator SwaggerLink => page.GetByRole(AriaRole.Link, new() { Name = "API Documentation (Swagger)" });
        public ILocator AcademyLink => page.GetByRole(AriaRole.Link, new() { Name = "RahulShettyAcademy.com" });
    }
}
