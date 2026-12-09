namespace SeekHouse.Accounts
{
    public static class PlayerIdRules
    {
        public const int IdLength = 11;
        public const string IdPrefix = "52";
        public const string DeveloperId = "52000000000";

        // Проверка формата ID
        public static bool IsValid(string playerId)
        {
            if (string.IsNullOrEmpty(playerId))
                return false;

            if (playerId.Length != IdLength)
                return false;

            if (!playerId.StartsWith(IdPrefix))
                return false;

            foreach (char character in playerId)
            {
                if (character < '0' || character > '9')
                    return false;
            }

            return true;
        }

        // Проверка коллекционного ID разработчика
        public static bool IsDeveloperId(string playerId)
        {
            return playerId == DeveloperId;
        }
    }
}
