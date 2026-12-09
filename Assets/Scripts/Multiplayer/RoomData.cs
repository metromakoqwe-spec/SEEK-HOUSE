using System;

namespace SeekHouse.Multiplayer
{
    public enum RoomVisibility
    {
        Public,
        Private
    }

    [Serializable]
    public class RoomData
    {
        public string roomCode;
        public string hostPlayerId;
        public string roomName;

        public int maxPlayers = 10;
        public int currentPlayers;

        public RoomVisibility visibility =
            RoomVisibility.Public;

        public bool isStarted;
        public bool isLocked;

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(roomCode)
                && SeekHouse.Accounts.PlayerIdRules.IsValid(hostPlayerId)
                && maxPlayers == 10
                && currentPlayers >= 0
                && currentPlayers <= maxPlayers;
        }

        public bool HasFreeSlots()
        {
            return !isStarted
                && !isLocked
                && currentPlayers < maxPlayers;
        }

        public bool IsPrivate()
        {
            return visibility == RoomVisibility.Private;
        }
    }
}
