
using System;
using UnityEngine;

namespace SeekHouse.Accounts
{
    public enum AccountRole
    {
        Player,
        Developer
    }

    [Serializable]
    public sealed class AccountData
    {
        public string playerId;
        public string email;
        public string username;
        public string displayName;
        public AccountRole role;

        public int level;
        public int wins;
        public int losses;
        public int matchesPlayed;

        public string[] collectibleUsernames = new string[4];

        public DateTime createdAt;

        public AccountData()
        {
            playerId = string.Empty;
            email = string.Empty;
            username = string.Empty;
            displayName = "Player";
            role = AccountRole.Player;

            level = 1;
            wins = 0;
            losses = 0;
            matchesPlayed = 0;

            collectibleUsernames = new string[4];
            createdAt = DateTime.UtcNow;
        }

        public float WinRate
        {
            get
            {
                if (matchesPlayed <= 0)
                    return 0f;

                return (float)wins / matchesPlayed * 100f;
            }
        }

        public bool IsDeveloper
        {
            get { return role == AccountRole.Developer; }
        }
    }
}
