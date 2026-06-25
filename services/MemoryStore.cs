using System;
using System.Collections.Generic;

namespace CybersecurityChatbot.Services
{
    public class MemoryStore
    {
        private Dictionary<string, List<string>> _userHistory = new Dictionary<string, List<string>>();

        public void Remember(string userName, string message)
        {
            if (!_userHistory.ContainsKey(userName))
            {
                _userHistory[userName] = new List<string>();
            }

            _userHistory[userName].Add($"[{DateTime.Now:HH:mm}] {message}");

            // Keep only last 20 messages
            if (_userHistory[userName].Count > 20)
            {
                _userHistory[userName].RemoveAt(0);
            }
        }

        public List<string> Recall(string userName)
        {
            return _userHistory.ContainsKey(userName)
                ? _userHistory[userName]
                : new List<string>();
        }

        public int GetMemoryCount(string userName)
        {
            return _userHistory.ContainsKey(userName)
                ? _userHistory[userName].Count
                : 0;
        }
    }
}
