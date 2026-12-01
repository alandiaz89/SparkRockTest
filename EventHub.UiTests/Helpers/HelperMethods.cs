namespace EventHub.UiTests.Helpers
{
    public static class HelperMethods
    {
         private const int MaxLength = 10;

         public static string RandomId(int length)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(length, 1);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(length, MaxLength);
            return Guid.NewGuid().ToString("N")[..length];
        }
    }
}