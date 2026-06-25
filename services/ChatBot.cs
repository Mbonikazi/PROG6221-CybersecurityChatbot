using System;
using System.Collections.Generic;

namespace CybersecurityChatbot.Services
{
    public class ChatBot
    {
        private KeywordResponder _keywordResponder;
        private SentimentDetector _sentimentDetector;
        private MemoryStore _memoryStore;
        private ActivityLogger _logger;
        private TaskManager _taskManager;
        private QuizManager _quizManager;

        private string _userName = "User";
        private string _lastTopic = "";
        private bool _quizActive = false;

        public ChatBot(ActivityLogger logger, TaskManager taskManager, QuizManager quizManager)
        {
            _keywordResponder = new KeywordResponder();
            _sentimentDetector = new SentimentDetector();
            _memoryStore = new MemoryStore();
            _logger = logger;
            _taskManager = taskManager;
            _quizManager = quizManager;
        }

        public void SetUserName(string name)
        {
            _userName = name;
            _logger.Log($"User name set to: {name}");
        }

        public string GetUserName() => _userName;

        public int GetMemoryCount()
        {
            return _memoryStore.GetMemoryCount(_userName);
        }

        public void SetLastTopic(string topic) => _lastTopic = topic;
        public string GetLastTopic() => _lastTopic;

        public string ProcessInput(string userInput)
        {
            string input = userInput.ToLower().Trim();

            if (string.IsNullOrEmpty(input))
                return "Please type something! I'm here to help with cybersecurity.";

            _memoryStore.Remember(_userName, userInput);

            // Check for Activity Log intent
            if (_keywordResponder.DetectLogIntent(input))
            {
                _logger.Log("User requested activity log");
                string log = _logger.GetRecentLog(10);

                if (_logger.HasMoreThan(10))
                {
                    return log + "\n\n💡 Type 'show more' to see the complete history.";
                }
                return log;
            }

            // Check for "show more"
            if (input == "show more" && _logger.GetCount() > 0)
            {
                _logger.Log("User requested full activity log");
                return _logger.GetFullLog();
            }

            // Check for Quiz intent
            if (_keywordResponder.DetectQuizIntent(input))
            {
                _logger.Log("Quiz started by user");
                _quizManager.ResetQuiz();
                _quizActive = true;
                return StartQuiz();
            }

            // Check for Task intent
            if (_keywordResponder.DetectTaskIntent(input))
            {
                string taskTitle = _keywordResponder.ExtractTaskFromInput(userInput);
                string result = _taskManager.AddTask(taskTitle, taskTitle, "");
                return result;
            }

            // Sentiment detection
            string sentiment = _sentimentDetector.DetectSentiment(input);
            if (sentiment == "negative" || sentiment == "worried")
            {
                _logger.Log($"User expressed {sentiment} sentiment");
                return "I understand this can be concerning. " + GetCybersecurityTip();
            }

            // Follow-up
            if (input.Contains("tell me more") || input.Contains("continue"))
            {
                if (!string.IsNullOrEmpty(_lastTopic))
                {
                    _logger.Log($"User asked for more info about: {_lastTopic}");
                    return GetFollowUpResponse(_lastTopic);
                }
                return "What would you like to know more about?";
            }

            // Name detection
            if (input.Contains("my name is") || (input.Contains("i am") && input.Contains("name")))
            {
                string name = ExtractName(userInput);
                if (!string.IsNullOrEmpty(name))
                {
                    SetUserName(name);
                    return $"Nice to meet you, {name}! I'm your cybersecurity assistant. How can I help you?";
                }
            }

            // Keyword responses
            if (_keywordResponder.HasKeyword(input))
            {
                string response = _keywordResponder.GetResponse(input);
                _lastTopic = GetTopicFromInput(input);
                _logger.Log($"Provided cybersecurity tip about: {_lastTopic}");
                return response;
            }

            // Greetings
            if (input.Contains("hello") || input.Contains("hi") || input.Contains("hey"))
            {
                return $"Hello {_userName}! 👋 Ask me about passwords, phishing, 2FA, or type 'start quiz'!";
            }

            // Help
            if (input.Contains("help"))
            {
                return GetHelpMessage();
            }

            // Quiz answer handling
            if (_quizActive && input.Length == 1 && input[0] >= 'a' && input[0] <= 'd')
            {
                return ProcessQuizAnswer(input);
            }

            _logger.Log("Unrecognized user input");
            return "I didn't quite understand that. Try 'help' for options.";
        }

        private string StartQuiz()
        {
            var question = _quizManager.GetCurrentQuestion();
            if (question == null)
                return "Quiz is empty.";

            string optionsText = "";
            char letter = 'A';
            foreach (var option in question.Options)
            {
                optionsText += $"\n{letter}. {option}";
                letter++;
            }

            return $"🎮 **QUIZ - Question 1 of {_quizManager.GetTotalQuestions()}** 🎮\n\n" +
                   $"📝 {question.Question}\n{optionsText}\n\nType A, B, C, or D to answer.";
        }

        private string ProcessQuizAnswer(string answer)
        {
            if (!_quizActive)
                return null;

            var currentQuestion = _quizManager.GetCurrentQuestion();
            bool isCorrect = _quizManager.SubmitAnswer(answer);
            string explanation = _quizManager.GetExplanation(isCorrect, currentQuestion);

            if (_quizManager.IsFinished())
            {
                _quizActive = false;
                string score = _quizManager.GetFinalScore();
                string message = _quizManager.GetFinalMessage();
                _logger.Log($"Quiz completed. Score: {score}");
                return $"{explanation}\n\n📊 **QUIZ COMPLETE!** 📊\n{score}\n{message}";
            }

            var nextQuestion = _quizManager.GetCurrentQuestion();
            string nextOptions = "";
            char letter = 'A';
            foreach (var option in nextQuestion.Options)
            {
                nextOptions += $"\n{letter}. {option}";
                letter++;
            }

            return $"{explanation}\n\n📝 **Next Question ({_quizManager.GetCurrentIndex() + 1}/{_quizManager.GetTotalQuestions()})** :\n{nextQuestion.Question}\n{nextOptions}";
        }

        private string GetCybersecurityTip()
        {
            string[] tips = {
                "🔐 Enable 2FA on all your important accounts!",
                "🔄 Update your passwords every 3 months.",
                "📧 Never click links in suspicious emails.",
                "💾 Backup your important files regularly."
            };
            Random rand = new Random();
            return tips[rand.Next(tips.Length)];
        }

        private string GetFollowUpResponse(string topic)
        {
            var responses = new Dictionary<string, string>
            {
                ["password"] = "More: Use a passphrase (3-4 random words) instead of complex passwords!",
                ["phishing"] = "More: Always check the sender's email domain for slight misspellings!",
                ["privacy"] = "More: Regularly clear your browser cache and use a VPN on public Wi-Fi!",
                ["2fa"] = "More: App-based authenticators are more secure than SMS!"
            };
            return responses.ContainsKey(topic) ? responses[topic] : "I can tell you more about passwords, phishing, 2FA, or privacy.";
        }

        private string GetTopicFromInput(string input)
        {
            if (input.Contains("password")) return "password";
            if (input.Contains("phish")) return "phishing";
            if (input.Contains("privacy")) return "privacy";
            if (input.Contains("2fa") || input.Contains("two factor")) return "2fa";
            return "cybersecurity";
        }

        private string ExtractName(string input)
        {
            string[] patterns = { "my name is ", "i am " };
            foreach (string pattern in patterns)
            {
                if (input.ToLower().Contains(pattern))
                {
                    int index = input.ToLower().IndexOf(pattern) + pattern.Length;
                    if (index < input.Length)
                    {
                        string name = input.Substring(index).Trim().Split(' ')[0];
                        return char.ToUpper(name[0]) + name.Substring(1).ToLower();
                    }
                }
            }
            return "";
        }

        private string GetHelpMessage()
        {
            return "🤖 **I can help with:**\n\n" +
                   "🔐 Cybersecurity: passwords, phishing, 2FA, privacy\n" +
                   "✅ Tasks: 'Add task to enable 2FA'\n" +
                   "🎮 Quiz: 'start quiz'\n" +
                   "📋 Activity: 'show activity log'";
        }
    }
}