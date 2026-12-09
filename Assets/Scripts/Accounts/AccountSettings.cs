using UnityEngine;

namespace SeekHouse.Accounts
{
    public static class AccountSettings
    {
        private const string UsernameKey = "SH_Username";
        private const string SensitivityKey = "SH_Sensitivity";
        private const string RememberLoginKey = "SH_RememberLogin";

        public static string Username
        {
            get => PlayerPrefs.GetString(UsernameKey, "Player");
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    PlayerPrefs.SetString(UsernameKey, value);
                    PlayerPrefs.Save();
                }
            }
        }

        public static float Sensitivity
        {
            get => PlayerPrefs.GetFloat(SensitivityKey, 1f);
            set
            {
                PlayerPrefs.SetFloat(
                    SensitivityKey,
                    Mathf.Clamp(value, 0.1f, 3f)
                );

                PlayerPrefs.Save();
            }
        }

        public static bool RememberLogin
        {
            get => PlayerPrefs.GetInt(RememberLoginKey, 1) == 1;
            set
            {
                PlayerPrefs.SetInt(
                    RememberLoginKey,
                    value ? 1 : 0
                );

                PlayerPrefs.Save();
            }
        }

        public static void ClearLocalSettings()
        {
            PlayerPrefs.DeleteKey(UsernameKey);
            PlayerPrefs.DeleteKey(SensitivityKey);
            PlayerPrefs.DeleteKey(RememberLoginKey);
            PlayerPrefs.Save();
        }
    }
}
