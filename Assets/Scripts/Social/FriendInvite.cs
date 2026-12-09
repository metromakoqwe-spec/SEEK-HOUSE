using System;

namespace SeekHouse.Social
{
    [Serializable]
    public class FriendInvite
    {
        public string senderId;
        public string receiverId;
        public string roomCode;
        public long createdAtUnix;
        public bool accepted;

        public bool IsValid()
        {
            return SeekHouse.Accounts.PlayerIdRules.IsValid(senderId)
                && SeekHouse.Accounts.PlayerIdRules.IsValid(receiverId)
                && !string.IsNullOrWhiteSpace(roomCode)
                && senderId != receiverId;
        }

        public void Accept()
        {
            accepted = true;
        }

        public void SetCreatedTime()
        {
            createdAtUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }
    }
}
