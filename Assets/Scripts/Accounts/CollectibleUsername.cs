using System;

namespace SeekHouse.Accounts
{
    [Serializable]
    public class CollectibleUsername
    {
        public string username;
        public string description =
            "Коллекционный юзернейм разработчика";

        public bool isUnlocked;

        public string DisplayName =>
            "@" + (username ?? string.Empty);

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(username)
                && UsernameRules.IsValid(username);
        }

        public string GetInfo()
        {
            return DisplayName +
                " — коллекционный юзернейм разработчика";
        }
    }
}
