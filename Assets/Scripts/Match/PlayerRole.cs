
using UnityEngine;

namespace SeekHouse.Match
{
    public enum PlayerRoleType
    {
        Survivor,
        Killer
    }

    public sealed class PlayerRole : MonoBehaviour
    {
        [SerializeField] private PlayerRoleType currentRole =
            PlayerRoleType.Survivor;

        public PlayerRoleType CurrentRole => currentRole;
        public bool IsKiller => currentRole == PlayerRoleType.Killer;
        public bool IsSurvivor => currentRole == PlayerRoleType.Survivor;

        public void SetRole(PlayerRoleType role)
        {
            currentRole = role;
            Debug.Log("SEEK HOUSE: Role assigned: " + currentRole);
        }
    }
}
