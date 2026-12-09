
using UnityEngine;

namespace SeekHouse.UI
{
    public static class GameSettings
    {
        private const string MusicKey = "SH_MusicVolume";
        private const string SoundKey = "SH_SoundVolume";
        private const string SensitivityKey = "SH_MouseSensitivity";
        private const string GraphicsKey = "SH_GraphicsQuality";

        public static float MusicVolume
        {
            get => PlayerPrefs.GetFloat(MusicKey, 0.7f);
            set
            {
                PlayerPrefs.SetFloat(MusicKey, Mathf.Clamp01(value));
                PlayerPrefs.Save();
            }
        }

        public static float SoundVolume
        {
            get => PlayerPrefs.GetFloat(SoundKey, 0.8f);
            set
            {
                PlayerPrefs.SetFloat(SoundKey, Mathf.Clamp01(value));
                PlayerPrefs.Save();
            }
        }

        public static float CameraSensitivity
        {
            get => PlayerPrefs.GetFloat(SensitivityKey, 1f);
            set
            {
                PlayerPrefs.SetFloat(SensitivityKey, Mathf.Clamp(value, 0.1f, 5f));
                PlayerPrefs.Save();
            }
        }

        public static int GraphicsQuality
        {
            get => PlayerPrefs.GetInt(GraphicsKey, 2);
            set
            {
                int quality = Mathf.Clamp(value, 0, QualitySettings.names.Length - 1);
                PlayerPrefs.SetInt(GraphicsKey, quality);
                QualitySettings.SetQualityLevel(quality);
                PlayerPrefs.Save();
            }
        }

        public static void Load()
        {
            AudioListener.volume = SoundVolume;

            if (QualitySettings.names.Length > 0)
            {
                int quality = Mathf.Clamp(
                    GraphicsQuality,
                    0,
                    QualitySettings.names.Length - 1
                );

                QualitySettings.SetQualityLevel(quality);
            }
        }

        public static void ResetToDefaults()
        {
            MusicVolume = 0.7f;
            SoundVolume = 0.8f;
            CameraSensitivity = 1f;

            if (QualitySettings.names.Length > 0)
                GraphicsQuality = Mathf.Min(2, QualitySettings.names.Length - 1);
        }
    }
}
