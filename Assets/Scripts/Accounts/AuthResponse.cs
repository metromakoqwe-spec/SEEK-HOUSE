using System;

namespace SeekHouse.Accounts
{
    [Serializable]
    public class AuthResponse
    {
        public bool success;
        public string message;

        public string accessToken;
        public string playerId;
        public string username;

        public string role;
        public PlayerProfile profile;

        public bool IsValid()
        {
            return success
                && PlayerIdRules.IsValid(playerId)
                && !string.IsNullOrWhiteSpace(accessToken)
                && !string.IsNullOrWhiteSpace(username);
        }

        public bool IsDeveloper()
        {
            return playerId == PlayerIdRules.DeveloperId
                && string.Equals(
                    role,
                    "Developer",
                    StringComparison.Ordinal
                );
        }
    }
}
