using UnityEngine;

namespace SeekHouse.Accounts
{
    public static class AuthTokenStorage
    {
        private const string TokenKey = "SEEK_HOUSE_AUTH_TOKEN";

        public static void SaveToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return;

            PlayerPrefs.SetString(TokenKey, token);
            PlayerPrefs.Save();
        }

        public static string LoadToken()
        {
            return PlayerPrefs.GetString(TokenKey, string.Empty);
        }

        public static bool HasToken()
        {
            return !string.IsNullOrEmpty(LoadToken());
        }

        public static void DeleteToken()
        {
            PlayerPrefs.DeleteKey(TokenKey);
            PlayerPrefs.Save();
        }
    }
}
