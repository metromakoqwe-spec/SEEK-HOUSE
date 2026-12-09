using System;
using UnityEngine;

namespace SeekHouse.Accounts
{
    public static class AccountSession
    {
        public static AuthResponse CurrentAccount { get; private set; }

        public static bool IsLoggedIn =>
            CurrentAccount != null &&
            CurrentAccount.IsValid();

        public static string PlayerId =>
            IsLoggedIn ? CurrentAccount.playerId : string.Empty;

        public static string Username =>
            IsLoggedIn ? CurrentAccount.username : string.Empty;

        public static bool IsDeveloper =>
            IsLoggedIn && CurrentAccount.IsDeveloper();

        public static event Action OnLogin;
        public static event Action OnLogout;

        public static bool SetAccount(AuthResponse response)
        {
            if (response == null || !response.IsValid())
                return false;

            CurrentAccount = response;
            OnLogin?.Invoke();

            return true;
        }

        public static void Logout()
        {
            if (CurrentAccount == null)
                return;

            CurrentAccount = null;
            OnLogout?.Invoke();
        }
    }
}
