
using System;
using UnityEngine;

namespace SeekHouse.Match
{
    public enum MatchWinner
    {
        None,
        Survivors,
        Killer
    }

    public sealed class MatchResult : MonoBehaviour
    {
        public MatchWinner Winner { get; private set; }

        public bool IsFinished { get; private set; }

        public event Action<MatchWinner> OnMatchFinished;

        public void FinishMatch(MatchWinner winner)
        {
            if (IsFinished || winner == MatchWinner.None)
                return;

            Winner = winner;
            IsFinished = true;

            Debug.Log("SEEK HOUSE: Match finished. Winner: " + winner);

            OnMatchFinished?.Invoke(Winner);
        }

        public void ResetMatch()
        {
            Winner = MatchWinner.None;
            IsFinished = false;
        }
    }
}
