
using UnityEngine;
using System;

namespace SeekHouse.Player
{
    public class StaminaSystem : MonoBehaviour
    {
        [Header("Stamina")]
        public float maxStamina = 100f;
        public float currentStamina = 100f;

        [Header("Consumption")]
        public float sprintDrain = 20f;
        public float recoveryRate = 15f;

        public bool IsExhausted => currentStamina <= 0f;
        public float NormalizedStamina => currentStamina / maxStamina;

        public event Action<float> OnStaminaChanged;

        private bool sprinting;

        private void Update()
        {
            if (sprinting && !IsExhausted)
                currentStamina -= sprintDrain * Time.deltaTime;
            else
                currentStamina += recoveryRate * Time.deltaTime;

            currentStamina = Mathf.Clamp(
                currentStamina, 0f, maxStamina
            );

            OnStaminaChanged?.Invoke(NormalizedStamina);
        }

        public void SetSprinting(bool value)
        {
            sprinting = value;
        }

        public bool CanSprint()
        {
            return currentStamina > 0f;
        }

        public void RestoreFullStamina()
        {
            currentStamina = maxStamina;
            OnStaminaChanged?.Invoke(NormalizedStamina);
        }
    }
}
