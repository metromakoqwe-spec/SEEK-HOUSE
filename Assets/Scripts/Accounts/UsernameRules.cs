using System;
using System.Text.RegularExpressions;

namespace SeekHouse.Accounts
{
    public static class UsernameRules
    {
        public const string DeveloperUsername = "dipper";
        public const int MinLength = 3;
        public const int MaxLength = 16;

        private static readonly Regex AllowedCharacters =
            new Regex("^[a-zA-Z0-9_]+$");

        public static bool IsValid(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            username = username.Trim();

            if (username.Length < MinLength ||
                username.Length > MaxLength)
                return false;

            return AllowedCharacters.IsMatch(username);
        }

        public static bool IsDeveloperUsername(string username)
        {
            return string.Equals(
                username?.Trim(),
                DeveloperUsername,
                StringComparison.OrdinalIgnoreCase
            );
        }

        public static string Normalize(string username)
        {
            return string.IsNullOrWhiteSpace(username)
                ? string.Empty
                : username.Trim().ToLowerInvariant();
        }
    }
}
