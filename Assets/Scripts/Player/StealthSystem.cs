
using UnityEngine;

namespace SeekHouse.Player
{
    public sealed class StealthSystem : MonoBehaviour
    {
        [Header("Stealth")]
        [SerializeField] private float crouchNoise = 0.2f;
        [SerializeField] private float walkNoise = 0.5f;
        [SerializeField] private float sprintNoise = 1f;

        [Header("Visibility")]
        [SerializeField] private float normalVisibility = 1f;
        [SerializeField] private float crouchVisibility = 0.65f;

        public float CurrentNoise { get; private set; }
        public float CurrentVisibility { get; private set; }

        private bool isCrouching;
        private bool isSprinting;

        private void Start()
        {
            CurrentNoise = walkNoise;
            CurrentVisibility = normalVisibility;
        }

        public void SetCrouching(bool value)
        {
            isCrouching = value;
            UpdateStealth();
        }

        public void SetSprinting(bool value)
        {
            isSprinting = value;
            UpdateStealth();
        }

        private void UpdateStealth()
        {
            if (isSprinting)
            {
                CurrentNoise = sprintNoise;
                CurrentVisibility = normalVisibility;
            }
            else if (isCrouching)
            {
                CurrentNoise = crouchNoise;
                CurrentVisibility = crouchVisibility;
            }
            else
            {
                CurrentNoise = walkNoise;
                CurrentVisibility = normalVisibility;
            }
        }

        public void ResetStealth()
        {
            isCrouching = false;
            isSprinting = false;
            UpdateStealth();
        }
    }
}
