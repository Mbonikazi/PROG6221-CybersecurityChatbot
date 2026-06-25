using System;
using System.Collections.Generic;
using CybersecurityChatbot.Models;

namespace CybersecurityChatbot.Services
{
    public class QuizManager
    {
        private List<QuizQuestion> _questions;
        private int _currentIndex = 0;
        private int _score = 0;
        private ActivityLogger _logger;

        public QuizManager(ActivityLogger logger)
        {
            _logger = logger;
            _questions = InitializeQuestions();
        }

        private List<QuizQuestion> InitializeQuestions()
        {
            return new List<QuizQuestion>
            {
                new QuizQuestion
                {
                    Question = "What should you do if you receive an email asking for your password?",
                    Options = new List<string> { "Reply with your password", "Delete the email", "Report the email as phishing", "Ignore it" },
                    CorrectAnswer = "C",
                    Explanation = "Correct! Reporting phishing emails helps prevent scams. Never share your password.",
                    Topic = "Phishing"
                },
                new QuizQuestion
                {
                    Question = "Which of the following is a strong password?",
                    Options = new List<string> { "password123", "Qw!9#mP$2kL@", "admin", "12345678" },
                    CorrectAnswer = "B",
                    Explanation = "Correct! Strong passwords contain uppercase, lowercase, numbers, and special characters.",
                    Topic = "Password Safety"
                },
                new QuizQuestion
                {
                    Question = "What is two-factor authentication (2FA)?",
                    Options = new List<string> { "A second password", "A security question", "An extra verification step", "A fingerprint only" },
                    CorrectAnswer = "C",
                    Explanation = "Correct! 2FA adds an extra layer of security by requiring a second verification method.",
                    Topic = "2FA"
                },
                new QuizQuestion
                {
                    Question = "What does 'HTTPS' indicate in a website URL?",
                    Options = new List<string> { "The site is free", "The connection is encrypted", "The site is popular", "The site is fast" },
                    CorrectAnswer = "B",
                    Explanation = "Correct! HTTPS encrypts data between your browser and the website, protecting your information.",
                    Topic = "Safe Browsing"
                },
                new QuizQuestion
                {
                    Question = "Is it safe to use public Wi-Fi without any protection?",
                    Options = new List<string> { "Yes, it's perfectly safe", "Only for banking", "No, it's risky", "Only if you have antivirus" },
                    CorrectAnswer = "C",
                    Explanation = "Correct! Public Wi-Fi is often unencrypted, making it easy for attackers to intercept your data.",
                    Topic = "Safe Browsing"
                },
                new QuizQuestion
                {
                    Question = "What is social engineering?",
                    Options = new List<string> { "Engineering social media", "Manipulating people to reveal information", "Building social networks", "Social media marketing" },
                    CorrectAnswer = "B",
                    Explanation = "Correct! Social engineering exploits human psychology rather than technical vulnerabilities.",
                    Topic = "Social Engineering"
                },
                new QuizQuestion
                {
                    Question = "What type of malware locks your files and demands payment?",
                    Options = new List<string> { "Virus", "Spyware", "Ransomware", "Adware" },
                    CorrectAnswer = "C",
                    Explanation = "Correct! Ransomware encrypts files and demands payment for the decryption key.",
                    Topic = "Malware"
                },
                new QuizQuestion
                {
                    Question = "What should you regularly review on your social media accounts?",
                    Options = new List<string> { "Number of friends", "Privacy settings", "Profile picture", "Post frequency" },
                    CorrectAnswer = "B",
                    Explanation = "Correct! Regularly reviewing privacy settings ensures you control who sees your information.",
                    Topic = "Privacy"
                },
                new QuizQuestion
                {
                    Question = "True or False: You should use the same password for multiple accounts.",
                    Options = new List<string> { "True", "False", "Sometimes", "Only for low-security sites" },
                    CorrectAnswer = "B",
                    Explanation = "Correct! Using unique passwords for each account prevents a single breach from compromising multiple accounts.",
                    Topic = "Password Safety"
                },
                new QuizQuestion
                {
                    Question = "What is a common sign of a phishing email?",
                    Options = new List<string> { "Professional language", "Urgent requests for personal information", "Known sender address", "Proper spelling" },
                    CorrectAnswer = "B",
                    Explanation = "Correct! Phishing emails often create urgency to trick you into acting without thinking.",
                    Topic = "Phishing"
                },
                new QuizQuestion
                {
                    Question = "Why is data backup important?",
                    Options = new List<string> { "It saves space", "It protects against data loss", "It makes your computer faster", "It prevents viruses" },
                    CorrectAnswer = "B",
                    Explanation = "Correct! Backups protect your data from hardware failure, ransomware, or accidental deletion.",
                    Topic = "Data Backup"
                }
            };
        }

        public QuizQuestion GetCurrentQuestion()
        {
            if (_currentIndex < _questions.Count)
                return _questions[_currentIndex];
            return null;
        }

        public bool SubmitAnswer(string answer)
        {
            if (_currentIndex >= _questions.Count)
                return false;

            var currentQuestion = _questions[_currentIndex];
            bool isCorrect = answer.ToUpper() == currentQuestion.CorrectAnswer.ToUpper();

            if (isCorrect)
            {
                _score++;
                _logger.Log($"Quiz: Answered question {_currentIndex + 1} correctly");
            }
            else
            {
                _logger.Log($"Quiz: Answered question {_currentIndex + 1} incorrectly (correct: {currentQuestion.CorrectAnswer})");
            }

            _currentIndex++;
            return isCorrect;
        }

        public string GetExplanation(bool isCorrect, QuizQuestion question)
        {
            if (isCorrect)
                return $"✅ {question.Explanation}";
            else
                return $"❌ The correct answer was {question.CorrectAnswer}. {question.Explanation}";
        }

        public bool IsFinished()
        {
            return _currentIndex >= _questions.Count;
        }

        public string GetFinalScore()
        {
            int percentage = (_score * 100) / _questions.Count;
            return $"You scored {_score} out of {_questions.Count} ({percentage}%)";
        }

        public string GetFinalMessage()
        {
            int percentage = (_score * 100) / _questions.Count;

            if (percentage >= 90)
                return "🏆 EXCELLENT! You're a cybersecurity expert! 🏆";
            else if (percentage >= 70)
                return "🎉 Good job! You have solid cybersecurity knowledge! 🎉";
            else if (percentage >= 50)
                return "📚 Not bad! Review the topics you missed to improve! 📚";
            else
                return "💪 Keep learning! Cybersecurity is important for everyone. Try again! 💪";
        }

        public int GetTotalQuestions() => _questions.Count;
        public int GetCurrentScore() => _score;
        public int GetCurrentIndex() => _currentIndex;

        public void ResetQuiz()
        {
            _currentIndex = 0;
            _score = 0;
            _logger.Log("Quiz reset and restarted");
        }
    }
}
