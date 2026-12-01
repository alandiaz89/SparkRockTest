using EventHub.UiTests.Helpers;
using EventHub.UiTests.Models.Auth;

namespace EventHub.UiTests.Builders
{
    public sealed class AuthBuilder
    {
        private string _email = $"api.user.{HelperMethods.RandomId(5)}@test.com";
        private string _password = $"Password.{HelperMethods.RandomId(6)}";

        public AuthBuilder WithPassword(string password)
        {
            _password = password;
            return this;
        }

        public AuthRequest Build() => new(_email, _password);
    }
}