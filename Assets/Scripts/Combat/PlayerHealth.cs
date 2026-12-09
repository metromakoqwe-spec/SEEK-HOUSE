using System;
using UnityEngine;
using SeekHouse.Multiplayer;

namespace SeekHouse.Combat
{
    public class PlayerHealth : MonoBehaviour
    {
        public const int KillerMaxHealth = 99999;
        public const int SurvivorMaxHealth = 100;

        [SerializeField] private PlayerRole role =
            PlayerRole.Survivor;

        public int CurrentHealth { get; private set; }
        public int MaxHealth { get; private set; }

        public bool IsDead => CurrentHealth <= 0;

        public event Action<int, int> OnHealthChanged;
        public event Action OnDied;

        private void Awake()
        {
            SetRole(role);
        }

        public void SetRole(PlayerRole newRole)
        {
            role = newRole;

            MaxHealth = role == PlayerRole.Killer
                ? KillerMaxHealth
                : SurvivorMaxHealth;

            CurrentHealth = MaxHealth;
            OnHealthChanged?.Invoke(
                CurrentHealth,
                MaxHealth
            );
        }

        public void TakeDamage(int damage)
        {
            if (damage <= 0 || IsDead)
                return;

            CurrentHealth = Mathf.Max(
                0,
                CurrentHealth - damage
            );

            OnHealthChanged?.Invoke(
                CurrentHealth,
                MaxHealth
            );

            if (IsDead)
                OnDied?.Invoke();
        }

        public void RestoreHealth(int amount)
        {
            if (amount <= 0 || IsDead)
                return;

            CurrentHealth = Mathf.Min(
                MaxHealth,
                CurrentHealth + amount
            );

            OnHealthChanged?.Invoke(
                CurrentHealth,
                MaxHealth
            );
        }
    }
}
