
using UnityEngine;

namespace SeekHouse.UI
{
    public static class MobileControlSettings
    {
        private const string SensitivityXKey = "SH_SensitivityX";
        private const string SensitivityYKey = "SH_SensitivityY";
        private const string ButtonSizeKey = "SH_ButtonSize";
        private const string ButtonOpacityKey = "SH_ButtonOpacity";
        private const string JoystickSizeKey = "SH_JoystickSize";
        private const string InvertYKey = "SH_InvertY";

        public static float SensitivityX
        {
            get => PlayerPrefs.GetFloat(SensitivityXKey, 1f);
            set => Save(SensitivityXKey, Mathf.Clamp(value, 0.1f, 5f));
        }

        public static float SensitivityY
        {
            get => PlayerPrefs.GetFloat(SensitivityYKey, 1f);
            set => Save(SensitivityYKey, Mathf.Clamp(value, 0.1f, 5f));
        }

        public static float ButtonSize
        {
            get => PlayerPrefs.GetFloat(ButtonSizeKey, 1f);
            set => Save(ButtonSizeKey, Mathf.Clamp(value, 0.6f, 1.8f));
        }

        public static float ButtonOpacity
        {
            get => PlayerPrefs.GetFloat(ButtonOpacityKey, 0.8f);
            set => Save(ButtonOpacityKey, Mathf.Clamp01(value));
        }

        public static float JoystickSize
        {
            get => PlayerPrefs.GetFloat(JoystickSizeKey, 1f);
            set => Save(JoystickSizeKey, Mathf.Clamp(value, 0.6f, 1.8f));
        }

        public static bool InvertY
        {
            get => PlayerPrefs.GetInt(InvertYKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(InvertYKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        private static void Save(string key, float value)
        {
            PlayerPrefs.SetFloat(key, value);
            PlayerPrefs.Save();
        }

        public static void ResetDefaults()
        {
            SensitivityX = 1f;
            SensitivityY = 1f;
            ButtonSize = 1f;
            ButtonOpacity = 0.8f;
            JoystickSize = 1f;
            InvertY = false;
        }
    }
}
