using System;
using System.Globalization;

namespace Cybertrap.Screens.Soc.Feed
{
    /// <summary>Writes a simulation step as the time of the crisis clock, hours:minutes:seconds.</summary>
    public static class CrisisTime
    {
        public static string Format(long step, int stepsPerGameSecond)
        {
            if (stepsPerGameSecond <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(stepsPerGameSecond), stepsPerGameSecond, "must be positive");
            }

            TimeSpan time = TimeSpan.FromSeconds(step / stepsPerGameSecond);
            return string.Format(
                CultureInfo.InvariantCulture, "{0:00}:{1:00}:{2:00}", (long)time.TotalHours, time.Minutes, time.Seconds);
        }
    }
}
