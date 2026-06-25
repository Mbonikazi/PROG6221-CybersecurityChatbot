using System.Collections.Generic;
using System.Linq;

namespace CybersecurityChatbot.Services
{
    public class SentimentDetector
    {
        private List<string> _negativeWords = new List<string>
        {
            "worried", "scared", "anxious", "nervous", "concerned",
            "hack", "hacked", "breach", "stolen", "virus",
            "attack", "scam", "fake", "dangerous", "unsafe"
        };

        private List<string> _positiveWords = new List<string>
        {
            "safe", "secure", "protected", "thanks", "helpful",
            "great", "good", "awesome", "learn", "understand"
        };

        public string DetectSentiment(string input)
        {
            string lowerInput = input.ToLower();

            foreach (string word in _negativeWords)
            {
                if (lowerInput.Contains(word))
                    return "negative";
            }

            foreach (string word in _positiveWords)
            {
                if (lowerInput.Contains(word))
                    return "positive";
            }

            return "neutral";
        }
    }
}
