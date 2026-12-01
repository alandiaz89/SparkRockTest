using Allure.Net.Commons;
using Allure.NUnit;
using Allure.NUnit.Attributes;
using EventHub.UiTests.Builders;
using EventHub.UiTests.Helpers;
using EventHub.UiTests.Hooks;
using System.Text.RegularExpressions;
using static Microsoft.Playwright.Assertions;

namespace EventHub.UiTests.Tests
{
    [TestFixture]
    [AllureNUnit]
    [AllureSuite("Authentication")]
    [Category("Ui")]
    [Category("Auth")]
    public sealed class LoginUiTests : HybridHooks
    {
        private static readonly Regex LoginUrl = new(@"/login/?$");

        [Test]
        [AllureFeature("Login")]
        [AllureStory("TC-AUTH-01 Authentication health check through the UI")]
        public async Task Login_AuthHealthCheck_RejectsInvalidInputAndAcceptsValidCredentials()
        {
            var password = HelperMethods.RandomId(6);
            var user = await RegisterUser(new AuthBuilder().WithPassword(password).Build());
            var login = Pages.LoginPage;

            await AllureApi.Step("Wrong password (valid password plus one character) shows the invalid credentials toast", async () =>
            {
                await login.LoginAsync(user.Email, password + "x");
                await Expect(login.InvalidCredentialsToast).ToBeVisibleAsync();
                await Expect(Page).ToHaveURLAsync(LoginUrl);
            });

            await AllureApi.Step("Empty email and password show both validation messages", async () =>
            {
                await login.LoginAsync(string.Empty, string.Empty);
                await Expect(login.EmailValidationMessage).ToBeVisibleAsync();
                await Expect(login.PasswordValidationMessage).ToBeVisibleAsync();
            });

            await AllureApi.Step("Password one character below the minimum is rejected", async () =>
            {
                await login.LoginAsync(user.Email, password[..5]);
                await Expect(login.PasswordValidationMessage).ToBeVisibleAsync();
                await Expect(Page).ToHaveURLAsync(LoginUrl);
            });

            await AllureApi.Step("Password of exactly the minimum length signs in", async () =>
            {
                var home = await login.LoginSuccessfullyAsync(user.Email, password);
                await Expect(home.UserEmail).ToHaveTextAsync(user.Email);
                await Expect(home.LogoutButton).ToBeVisibleAsync();
                await Expect(Page).Not.ToHaveURLAsync(LoginUrl);
            });
        }
    }
}
