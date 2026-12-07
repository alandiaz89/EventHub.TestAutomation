using EventHub.Core.Models.Bookings;
using EventHub.Core.TestData;
using EventHub.Core.Helpers;

namespace EventHub.Core.Builders
{
    public sealed class BookingBuilder()
    {
        private string _name = $"{HelperMethods.Random(BookingData.FirstName)} {HelperMethods.Random(BookingData.LastName)}";

        private string _email = BookingData.Email;

        private string _phone = BookingData.Phone;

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