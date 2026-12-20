namespace HookHarbor.Services
{
    public static class RetryPolicy
    {
        public const int MaxAttempts = 5;

        private static readonly TimeSpan[] Delays =
        {
            TimeSpan.FromSeconds(10),
            TimeSpan.FromSeconds(30),
            TimeSpan.FromMinutes(1),
            TimeSpan.FromMinutes(5),
            TimeSpan.FromMinutes(15)
        };

        public static TimeSpan GetDelay(int attemptCount)
        {
            int index = Math.Clamp(attemptCount - 1, 0, Delays.Length - 1);
            return Delays[index];
        }
    }
}
