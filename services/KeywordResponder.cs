using System;
using System.Collections.Generic;
using System.Linq;

namespace CybersecurityChatbot.Services
{
    public class KeywordResponder
    {
        private Dictionary<string, List<string>> _keywordResponses;
        private Random _random = new Random();

        public KeywordResponder()
        {
            _keywordResponses = new Dictionary<string, List<string>>
            {
                ["password"] = new List<string>
                {
                    "🔑 Tip: Use a strong password with 12+ characters, numbers, and symbols!",
                    "🔐 Never reuse passwords across different sites! Use a password manager.",
                    "⚠️ Change your passwords every 3-6 months and enable 2FA when possible."
                },
                ["phishing"] = new List<string>
                {
                    "🎣 Phishing emails often create urgency. Always check the sender's email address!",
                    "📧 Never click links in suspicious emails. Hover over links to see the real URL.",
                    "🚨 Report phishing attempts to your IT department or the legitimate company."
                },
                ["privacy"] = new List<string>
                {
                    "🔒 Review your privacy settings on social media monthly!",
                    "👁️ Limit what personal information you share online.",
                    "📱 Check app permissions - does your flashlight need access to your contacts?"
                },
                ["scam"] = new List<string>
                {
                    "🚨 If something sounds too good to be true, it probably is!",
                    "📞 Never give personal info over the phone to unsolicited callers.",
                    "💸 Legitimate companies won't ask for payment via gift cards."
                },
                ["malware"] = new List<string>
                {
                    "🛡️ Keep your antivirus software updated and run regular scans!",
                    "💾 Always download software from official websites only.",
                    "🔧 Enable automatic updates for your operating system and applications."
                },
                ["2fa"] = new List<string>
                {
                    "📱 Enable 2FA on all accounts that offer it! It adds a crucial security layer.",
                    "🔐 Use an authenticator app instead of SMS when possible - it's more secure.",
                    "✅ Two-factor authentication stops 99.9% of automated attacks."
                }
            };
        }

        public bool HasKeyword(string input)
        {
            return _keywordResponses.Keys.Any(k => input.Contains(k));
        }

        public string GetResponse(string input)
        {
            var matchedKeywords = _keywordResponses.Keys
                .Where(k => input.Contains(k))
                .ToList();

            if (matchedKeywords.Count == 0)
                return string.Empty;

            string keyword = matchedKeywords[0];
            var responses = _keywordResponses[keyword];
            return responses[_random.Next(responses.Count)];
        }

        // NLP Methods for Part 3
        public bool DetectTaskIntent(string input)
        {
            string[] taskPhrases = {
                "add task", "add a task", "create task", "new task",
                "i need to", "i must", "i have to", "remind me to",
                "enable", "set up", "configure", "todo", "to-do"
            };
            return taskPhrases.Any(phrase => input.Contains(phrase));
        }

        public bool DetectReminderIntent(string input)
        {
            string[] reminderPhrases = {
                "remind me", "reminder", "set a reminder", "don't forget",
                "in days", "tomorrow", "next week"
            };
            return reminderPhrases.Any(phrase => input.Contains(phrase));
        }

        public bool DetectQuizIntent(string input)
        {
            string[] quizPhrases = {
                "start quiz", "take quiz", "quiz me", "test my knowledge",
                "play game", "cybersecurity quiz", "take the quiz"
            };
            return quizPhrases.Any(phrase => input.Contains(phrase));
        }

        public bool DetectLogIntent(string input)
        {
            string[] logPhrases = {
                "show activity log", "what have you done", "what did you do",
                "show log", "recent actions", "activity log", "what have you done for me"
            };
            return logPhrases.Any(phrase => input.Contains(phrase));
        }

        public string ExtractTaskFromInput(string input)
        {
            string[] prefixes = { "add task", "add a task", "create task", "i need to", "remind me to" };

            string lowerInput = input.ToLower();
            foreach (string prefix in prefixes)
            {
                if (lowerInput.Contains(prefix))
                {
                    int index = lowerInput.IndexOf(prefix) + prefix.Length;
                    if (index < input.Length)
                    {
                        string task = input.Substring(index).Trim();
                        if (task.Length > 0)
                            task = char.ToUpper(task[0]) + task.Substring(1).ToLower();
                        return task;
                    }
                }
            }

            return input.Length > 50 ? input.Substring(0, 50) : input;
        }

        public string ExtractReminderTime(string input)
        {
            string lowerInput = input.ToLower();

            if (lowerInput.Contains("tomorrow"))
                return DateTime.Now.AddDays(1).ToString("dd MMM yyyy");
            if (lowerInput.Contains("in 3 days"))
                return DateTime.Now.AddDays(3).ToString("dd MMM yyyy");
            if (lowerInput.Contains("in 5 days"))
                return DateTime.Now.AddDays(5).ToString("dd MMM yyyy");
            if (lowerInput.Contains("in 7 days") || lowerInput.Contains("in a week"))
                return DateTime.Now.AddDays(7).ToString("dd MMM yyyy");

            return "soon";
        }
    }
}
