using System;

namespace SeekHouse.Multiplayer
{
    [Serializable]
    public class MatchResult
    {
        public string matchId;
        public string winner;
        public string playerId;

        public int kills;
        public int survivalSeconds;
        public int experienceEarned;

        public bool playerWon;

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(matchId)
                && SeekHouse.Accounts.PlayerIdRules.IsValid(playerId)
                && (winner == "Killer" || winner == "Survivors");
        }

        public string GetResultText()
        {
            return playerWon ? "ПОБЕДА" : "ПОРАЖЕНИЕ";
        }
    }
}
