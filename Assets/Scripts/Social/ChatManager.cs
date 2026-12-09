using System;
using System.Collections.Generic;
using UnityEngine;
using SeekHouse.Accounts;

namespace SeekHouse.Social
{
    public class ChatManager : MonoBehaviour
    {
        public static ChatManager Instance { get; private set; }

        [SerializeField] private int maxMessages = 50;

        private readonly List<ChatMessage> messages =
            new List<ChatMessage>();

        public IReadOnlyList<ChatMessage> Messages => messages;

        public event Action<ChatMessage> OnMessageReceived;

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

        public bool AddReceivedMessage(ChatMessage message)
        {
            if (message == null || !message.IsValid())
                return false;

            messages.Add(message);

            int limit = Mathf.Max(1, maxMessages);

            while (messages.Count > limit)
                messages.RemoveAt(0);

            OnMessageReceived?.Invoke(message);
            return true;
        }

        public void ClearMessages()
        {
            messages.Clear();
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}
