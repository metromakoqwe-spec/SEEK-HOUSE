using System;

namespace SeekHouse.Multiplayer
{
    public enum GameMap
    {
        BlueHouse,
        AbandonedSchool,
        Hospital,
        Supermarket,
        GiantRoom
    }

    [Serializable]
    public class MapData
    {
        public GameMap map;
        public string mapName;
        public string description;
        public bool isUnlocked = true;

        public string GetDisplayName()
        {
            switch (map)
            {
                case GameMap.BlueHouse:
                    return "Синий дом";

                case GameMap.AbandonedSchool:
                    return "Заброшенная школа";

                case GameMap.Hospital:
                    return "Больница";

                case GameMap.Supermarket:
                    return "Супермаркет";

                case GameMap.GiantRoom:
                    return "Огромная комната";

                default:
                    return "Неизвестная карта";
            }
        }
    }
}
