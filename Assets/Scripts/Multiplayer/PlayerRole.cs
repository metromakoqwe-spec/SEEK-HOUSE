using System;

namespace SeekHouse.Multiplayer
{
    public enum PlayerRole
    {
        None,
        Killer,
        Survivor
    }

    [Serializable]
    public class PlayerRoleData
    {
        public string playerId;
        public PlayerRole role;

        public bool IsValid()
        {
            return SeekHouse.Accounts.PlayerIdRules.IsValid(playerId)
                && role != PlayerRole.None;
        }

        public bool IsKiller()
        {
            return role == PlayerRole.Killer;
        }

        public bool IsSurvivor()
        {
            return role == PlayerRole.Survivor;
        }
    }
}
