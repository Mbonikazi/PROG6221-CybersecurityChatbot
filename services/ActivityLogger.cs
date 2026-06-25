using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CybersecurityChatbot.Services
{
    public class ActivityLogger
    {
        private List<string> _log = new List<string>();

        public void Log(string action)
        {
            string timestamp = DateTime.Now.ToString("[HH:mm:ss] ");
            string entry = timestamp + action;
            _log.Add(entry);
            System.Diagnostics.Debug.WriteLine($"LOG: {entry}");
        }

        public string GetRecentLog(int count = 10)
        {
            if (_log.Count == 0)
                return "No activities recorded yet.";

            int takeCount = Math.Min(count, _log.Count);
            var recentEntries = _log.Skip(_log.Count - takeCount).ToList();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Here's a summary of recent actions:");

            for (int i = 0; i < recentEntries.Count; i++)
            {
                sb.AppendLine($"  {i + 1}. {recentEntries[i]}");
            }

            return sb.ToString();
        }

        public string GetFullLog()
        {
            if (_log.Count == 0)
                return "No activities recorded yet.";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Here's the complete activity history:");

            for (int i = 0; i < _log.Count; i++)
            {
                sb.AppendLine($"  {i + 1}. {_log[i]}");
            }

            return sb.ToString();
        }

        public int GetCount() => _log.Count;

        public bool HasMoreThan(int count) => _log.Count > count;
    }
}
