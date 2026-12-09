using System;

namespace SeekHouse.Multiplayer
{
    [Serializable]
    public class MatchSettings
    {
        public const int MaxPlayers = 10;
        public const int KillerCount = 1;
        public const int SurvivorCount = 9;

        public const int PreparationSeconds = 35;
        public const int RoundSeconds = 210;

        public const float KillerSpeedMultiplier = 1.12f;

        public const int MinimumPlayers = 2;

        public bool IsValidPlayerCount(int playerCount)
        {
            return playerCount >= MinimumPlayers
                && playerCount <= MaxPlayers;
        }

        public bool HasFullTeam(int playerCount)
        {
            return playerCount == MaxPlayers;
        }

        public int GetSurvivorCount(int playerCount)
        {
            if (playerCount <= 0)
                return 0;

            return playerCount - KillerCount;
        }
    }
}
