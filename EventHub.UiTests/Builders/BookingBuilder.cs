using EventHub.UiTests.Helpers;
using EventHub.UiTests.Models.Bookings;

namespace EventHub.UiTests.Builders
{
    public sealed class BookingBuilder(string email)
    {
        private string _name = $"Test Customer {HelperMethods.RandomId(5)}";
        private string _email = email;
        private string _phone = Random.Shared.NextInt64(6_000_000_000, 9_999_999_999).ToString();

        public BookingBuilder WithName(string name)
        {
            _name = name;
            return this;
        }

        public BookingBuilder WithEmail(string email)
        {
            _email = email;
            return this;
        }

        public BookingBuilder WithPhone(string phone)
        {
            _phone = phone;
            return this;
        }

        public BookingRequest Build() => new(_name, _email, _phone);
    }
}