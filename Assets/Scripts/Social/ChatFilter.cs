using System.Text.RegularExpressions;

namespace SeekHouse.Social
{
    public static class ChatFilter
    {
        public const int MaxMessageLength = 300;

        private static readonly Regex LinkPattern =
            new Regex(
                @"(https?://|www\.)",
                RegexOptions.IgnoreCase
            );

        public static bool IsAllowed(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return false;

            string clean = message.Trim();

            if (clean.Length > MaxMessageLength)
                return false;

            if (LinkPattern.IsMatch(clean))
                return false;

            return true;
        }

        public static string Clean(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return string.Empty;

            string clean = message.Trim();

            if (clean.Length > MaxMessageLength)
                clean = clean.Substring(0, MaxMessageLength);

            return clean;
        }
    }
}
