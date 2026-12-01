using EventHub.UiTests.Elements;
using Microsoft.Playwright;

namespace EventHub.UiTests.Pages
{
    public sealed class LoginPage(LoginElements loginElements, HomePage homePage)
    {
        public ILocator InvalidCredentialsToast => loginElements.InvalidCredentialsToast;
        public ILocator EmailValidationMessage => loginElements.EmailValidationMessage;
        public ILocator PasswordValidationMessage => loginElements.PasswordValidationMessage;

        public async Task FillCredentialsAsync(string email, string password)
        {
            await loginElements.EmailInput.FillAsync(email);
            await loginElements.PasswordInput.FillAsync(password);
        }

        public async Task ClickSignInAsync()
        {
            await loginElements.SignInButton.ClickAsync();
        }

        /// <summary>Fills and submits the form. Use for any outcome, including rejected logins.</summary>
        public async Task LoginAsync(string email, string password)
        {
            await FillCredentialsAsync(email, password);
            await ClickSignInAsync();
        }

        /// <summary>Submits credentials expected to be accepted and returns the page the app lands on.</summary>
        public async Task<HomePage> LoginSuccessfullyAsync(string email, string password)
        {
            await LoginAsync(email, password);
            return homePage;
        }
    }
}
