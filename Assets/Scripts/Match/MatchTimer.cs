
using System;
using UnityEngine;

namespace SeekHouse.Match
{
    public sealed class MatchTimer : MonoBehaviour
    {
        [Header("Match Duration")]
        [SerializeField] private float matchDuration = 240f;

        public float TimeRemaining { get; private set; }
        public bool IsRunning { get; private set; }

        public event Action<float> OnTimeChanged;
        public event Action OnTimeExpired;

        private void Start()
        {
            ResetTimer();
        }

        private void Update()
        {
            if (!IsRunning)
                return;

            TimeRemaining -= Time.deltaTime;

            if (TimeRemaining <= 0f)
            {
                TimeRemaining = 0f;
                IsRunning = false;

                OnTimeChanged?.Invoke(TimeRemaining);
                OnTimeExpired?.Invoke();
                return;
            }

            OnTimeChanged?.Invoke(TimeRemaining);
        }

        public void StartTimer()
        {
            if (TimeRemaining <= 0f)
                ResetTimer();

            IsRunning = true;
        }

        public void PauseTimer()
        {
            IsRunning = false;
        }

        public void ResetTimer()
        {
            TimeRemaining = Mathf.Max(1f, matchDuration);
            IsRunning = false;
            OnTimeChanged?.Invoke(TimeRemaining);
        }

        public string GetFormattedTime()
        {
            int totalSeconds = Mathf.CeilToInt(TimeRemaining);
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;

            return $"{minutes:00}:{seconds:00}";
        }
    }
}
