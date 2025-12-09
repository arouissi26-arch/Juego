using System;
using System.Collections.Generic;
using System.Text;
using DetectiveDeMentiras.Data;
using UnityEngine;

namespace DetectiveDeMentiras.Managers
{
    public class ChatManager
    {
        private readonly Dictionary<string, List<ChatMessage>> _historyBySuspect = new Dictionary<string, List<ChatMessage>>();
        private readonly int _maxMessagesForContext;

        public ChatManager(int maxMessagesForContext = 10)
        {
            _maxMessagesForContext = Mathf.Max(2, maxMessagesForContext);
        }

        public void AppendMessage(string suspectName, ChatMessage message)
        {
            if (string.IsNullOrEmpty(suspectName) || message == null)
            {
                Debug.LogError("ChatManager: suspectName or message is null.");
                return;
            }

            if (!_historyBySuspect.ContainsKey(suspectName))
            {
                _historyBySuspect[suspectName] = new List<ChatMessage>();
            }

            _historyBySuspect[suspectName].Add(message);
        }

        public List<ChatMessage> GetHistory(string suspectName)
        {
            if (string.IsNullOrEmpty(suspectName) || !_historyBySuspect.ContainsKey(suspectName))
            {
                return new List<ChatMessage>();
            }

            return new List<ChatMessage>(_historyBySuspect[suspectName]);
        }

        public string GetRecentHistoryText(string suspectName)
        {
            var history = GetHistory(suspectName);
            var start = Mathf.Max(0, history.Count - _maxMessagesForContext);
            var builder = new StringBuilder();
            for (int i = start; i < history.Count; i++)
            {
                var entry = history[i];
                var role = entry.fromPlayer ? "Player" : suspectName;
                builder.AppendLine($"{role}: {entry.message}");
            }

            return builder.ToString();
        }

        public void ClearAll()
        {
            _historyBySuspect.Clear();
        }
    }
}
