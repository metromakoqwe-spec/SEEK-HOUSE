using System;

namespace SeekHouse.Multiplayer
{
    public enum MatchPhase
    {
        WaitingForPlayers,
        Preparing,
        Hunting,
        Finished
    }

    [Serializable]
    public class MatchState
    {
        public string roomCode;
        public MatchPhase phase = MatchPhase.WaitingForPlayers;

        public int remainingSeconds;
        public int aliveSurvivors;

        public string winner;
        public long startedAtUnix;

        public bool IsRunning =>
            phase == MatchPhase.Preparing ||
            phase == MatchPhase.Hunting;

        public bool IsFinished =>
            phase == MatchPhase.Finished;

        public void SetPhase(MatchPhase newPhase)
        {
            phase = newPhase;

            if (newPhase == MatchPhase.Hunting)
                startedAtUnix =
                    DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }

        public void Finish(string winningSide)
        {
            winner = winningSide;
            remainingSeconds = 0;
            phase = MatchPhase.Finished;
        }
    }
}
