using UnityEngine;

namespace SeekHouse.Voice
{
    public static class ProximityVoiceSettings
    {
        private const string DistanceKey = "SH_VoiceDistance";

        public const float DefaultDistance = 15f;
        public const float MinimumDistance = 5f;
        public const float MaximumDistance = 35f;

        public static float VoiceDistance
        {
            get => PlayerPrefs.GetFloat(
                DistanceKey,
                DefaultDistance
            );

            set
            {
                PlayerPrefs.SetFloat(
                    DistanceKey,
                    Mathf.Clamp(
                        value,
                        MinimumDistance,
                        MaximumDistance
                    )
                );

                PlayerPrefs.Save();
            }
        }

        public static float CalculateVolume(
            float distance,
            float maxDistance)
        {
            if (distance >= maxDistance)
                return 0f;

            if (distance <= 0f)
                return 1f;

            return 1f - distance / maxDistance;
        }
    }
}
