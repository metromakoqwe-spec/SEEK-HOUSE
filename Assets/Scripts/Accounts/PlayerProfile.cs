using System;
using UnityEngine;

namespace SeekHouse.Accounts
{
    [Serializable]
    public class PlayerProfile
    {
        public string playerId;
        public string username = "Player";
        public string displayName = "Player";

        public int level = 1;
        public int experience;
        public int wins;
        public int losses;
        public int matchesPlayed;

        public string[] collectibleUsernames = new string[4];

        public float WinRate
        {
            get
            {
                if (matchesPlayed <= 0)
                    return 0f;

                return (float)wins / matchesPlayed * 100f;
            }
        }

        public void AddWin()
        {
            wins++;
            matchesPlayed++;
        }

        public void AddLoss()
        {
            losses++;
            matchesPlayed++;
        }

        public void AddExperience(int amount)
        {
            if (amount <= 0)
                return;

            experience += amount;

            while (experience >= level * 100)
            {
                experience -= level * 100;
                level++;
            }
        }

        public bool IsCollectibleUsername(string value)
        {
            if (string.IsNullOrWhiteSpace(value)
                || collectibleUsernames == null)
                return false;

            foreach (string usernameValue in collectibleUsernames)
            {
                if (string.Equals(
                    usernameValue,
                    value,
                    StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }
    }
}
