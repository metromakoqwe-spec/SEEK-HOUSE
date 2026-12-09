using System;
using UnityEngine;

namespace SeekHouse.Multiplayer
{
    public class MatchTimer : MonoBehaviour
    {
        public int RemainingSeconds { get; private set; }

        public bool IsRunning { get; private set; }

        public event Action<int> OnTimeChanged;
        public event Action OnTimerFinished;

        private float timeAccumulator;

        public void StartTimer(int seconds)
        {
            RemainingSeconds = Mathf.Max(0, seconds);
            timeAccumulator = 0f;
            IsRunning = RemainingSeconds > 0;

            OnTimeChanged?.Invoke(RemainingSeconds);

            if (!IsRunning)
                OnTimerFinished?.Invoke();
        }

        public void StopTimer()
        {
            IsRunning = false;
            timeAccumulator = 0f;
        }

        private void Update()
        {
            if (!IsRunning)
                return;

            timeAccumulator += Time.deltaTime;

            while (timeAccumulator >= 1f && IsRunning)
            {
                timeAccumulator -= 1f;
                RemainingSeconds--;

                OnTimeChanged?.Invoke(RemainingSeconds);

                if (RemainingSeconds <= 0)
                {
                    RemainingSeconds = 0;
                    IsRunning = false;
                    OnTimerFinished?.Invoke();
                }
            }
        }

        public string GetFormattedTime()
        {
            int minutes = RemainingSeconds / 60;
            int seconds = RemainingSeconds % 60;

            return minutes.ToString("00") + ":" +
                   seconds.ToString("00");
        }
    }
}
