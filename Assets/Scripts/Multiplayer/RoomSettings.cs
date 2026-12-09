using System;

namespace SeekHouse.Multiplayer
{
    [Serializable]
    public class RoomSettings
    {
        public bool isPrivate;
        public string roomPassword;
        public int maxPlayers = 10;
        public bool allowFriendsOnly;

        public bool IsValid()
        {
            if (maxPlayers != 10)
                return false;

            if (isPrivate &&
                string.IsNullOrWhiteSpace(roomPassword))
                return false;

            return true;
        }

        public bool CanJoin(string password)
        {
            if (!isPrivate)
                return true;

            return roomPassword == password;
        }

        public void SetPrivate(bool value)
        {
            isPrivate = value;

            if (!isPrivate)
                roomPassword = string.Empty;
        }
    }
}
