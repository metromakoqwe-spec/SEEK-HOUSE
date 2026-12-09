using System;

namespace SeekHouse.Social
{
    [Serializable]
    public class FriendData
    {
        public string playerId;
        public string username;
        public bool isOnline;
        public bool isFriend;
        public long lastSeenUnix;

        public bool IsValid()
        {
            return SeekHouse.Accounts.PlayerIdRules.IsValid(playerId)
                && !string.IsNullOrWhiteSpace(username);
        }

        public void SetOnline(bool online)
        {
            isOnline = online;

            if (!online)
            {
                lastSeenUnix =
                    DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            }
        }

        public string GetStatus()
        {
            return isOnline ? "В сети" : "Не в сети";
        }
    }
}
