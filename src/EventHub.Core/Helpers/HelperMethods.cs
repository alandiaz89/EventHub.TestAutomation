namespace EventHub.Core.Helpers
{
    public  static class HelperMethods
    {
        private const int MaxLenght = 10;
        public static string RandomId(int length)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(length, 1);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(length, MaxLenght);
            return Guid.NewGuid().ToString("N")[..length];
        }

        public static T Random<T>(IReadOnlyList<T> options) => options[System.Random.Shared.Next(options.Count)];
    }
}