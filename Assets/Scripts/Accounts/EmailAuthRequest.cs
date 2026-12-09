using System;

namespace SeekHouse.Accounts
{
    [Serializable]
    public class EmailAuthRequest
    {
        public string email;
        public string password;
        public string confirmPassword;

        public bool IsRegistrationValid()
        {
            return IsEmailValid(email)
                && IsPasswordValid(password)
                && password == confirmPassword;
        }

        public bool IsLoginValid()
        {
            return IsEmailValid(email)
                && IsPasswordValid(password);
        }

        private bool IsEmailValid(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return value.Contains("@")
                && value.Contains(".");
        }

        private bool IsPasswordValid(string value)
        {
            return !string.IsNullOrEmpty(value)
                && value.Length >= 8;
        }
    }
}
