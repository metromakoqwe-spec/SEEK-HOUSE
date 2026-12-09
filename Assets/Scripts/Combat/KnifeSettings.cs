namespace SeekHouse.Combat
{
    public static class KnifeSettings
    {
        public const int Damage = 100;

        public const float AttackDistance = 2.2f;
        public const float AttackCooldown = 0.8f;

        public const float SwingAnimationDuration = 0.45f;
        public const float InspectAnimationDuration = 2f;

        public static int GetDamage(string bodyPart)
        {
            // Урон одинаковый по любой части тела.
            return Damage;
        }

        public static bool CanAttack(
            float distance,
            float maxDistance)
        {
            return distance <= maxDistance;
        }

        public static bool IsCooldownFinished(
            float currentTime,
            float lastAttackTime)
        {
            return currentTime - lastAttackTime >= AttackCooldown;
        }
    }
}
