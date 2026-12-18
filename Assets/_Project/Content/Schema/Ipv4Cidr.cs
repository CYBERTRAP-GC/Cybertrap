using System.Globalization;

namespace Cybertrap.Content.Schema
{
    public static class Ipv4Cidr
    {
        /// <summary>True for an IPv4 network such as 10.1.20.0/24.</summary>
        public static bool IsValid(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            string[] halves = text.Split('/');
            return halves.Length == 2 && IsAddress(halves[0]) && IsPrefix(halves[1]);
        }

        private static bool IsAddress(string text)
        {
            string[] parts = text.Split('.');
            if (parts.Length != ItModelConstants.Ipv4PartCount)
            {
                return false;
            }

            foreach (string part in parts)
            {
                if (!byte.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out _))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsPrefix(string text)
        {
            return int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int length)
                   && length <= ItModelConstants.MaxIpv4PrefixLength;
        }
    }
}
