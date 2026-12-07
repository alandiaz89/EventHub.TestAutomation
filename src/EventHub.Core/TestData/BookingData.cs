using EventHub.Core.Helpers;

namespace EventHub.Core.TestData
{
    public static class BookingData
    {
        public static readonly IReadOnlyList<string> FirstName =
        [
            "James", "Emily", "Michael", "Sarah", "David",
            "Jessica", "Daniel", "Ashley", "Matthew", "Megan"
        ];

        public static readonly IReadOnlyList<string> LastName =
        [
            "Smith", "Johnson", "Williams", "Brown", "Jones",
            "Miller", "Davis", "Wilson", "Anderson", "Taylor"
        ];

        public static readonly string Email = $"booking_test{HelperMethods.RandomId(5)}@test.com";

        public static readonly string Phone = Random.Shared.NextInt64(6_000_000_000, 9_999_999_999).ToString(); 
    }
}