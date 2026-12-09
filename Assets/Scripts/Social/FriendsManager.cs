using System;
using System.Collections.Generic;
using UnityEngine;
using SeekHouse.Accounts;

namespace SeekHouse.Social
{
    public class FriendsManager : MonoBehaviour
    {
        public static FriendsManager Instance { get; private set; }

        private readonly List<FriendData> friends =
            new List<FriendData>();

        public IReadOnlyList<FriendData> Friends => friends;

        public event Action OnFriendsChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public bool AddFriend(FriendData friend)
        {
            if (friend == null || !friend.IsValid())
                return false;

            if (friend.playerId == AccountSession.PlayerId)
                return false;

            if (FindFriend(friend.playerId) != null)
                return false;

            friend.isFriend = true;
            friends.Add(friend);

            OnFriendsChanged?.Invoke();
            return true;
        }

        public bool RemoveFriend(string playerId)
        {
            FriendData friend = FindFriend(playerId);

            if (friend == null)
                return false;

            friends.Remove(friend);
            OnFriendsChanged?.Invoke();

            return true;
        }

        public FriendData FindFriend(string playerId)
        {
            if (string.IsNullOrWhiteSpace(playerId))
                return null;

            return friends.Find(
                friend => friend.playerId == playerId
            );
        }

        public void ClearFriends()
        {
            friends.Clear();
            OnFriendsChanged?.Invoke();
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}
