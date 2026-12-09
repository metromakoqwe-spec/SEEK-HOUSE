using System;

namespace SeekHouse.Social
{
    [Serializable]
    public class ChatMessage
    {
        public string senderId;
        public string senderUsername;
        public string message;
        public long timestampUnix;
        public string roomCode;

        public bool IsValid()
        {
            return SeekHouse.Accounts.PlayerIdRules.IsValid(senderId)
                && !string.IsNullOrWhiteSpace(senderUsername)
                && !string.IsNullOrWhiteSpace(message)
                && message.Length <= 300;
        }

        public void SetTimestamp()
        {
            timestampUnix =
                DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }
    }
}
