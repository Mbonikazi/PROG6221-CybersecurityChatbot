using System;
using System.Linq;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using CybersecurityChatbot.Services;
using CybersecurityChatbot.Models;

namespace CyberSecurityChatbot
{
    public partial class MainWindow : Window
    {
        // Services
        private ChatBot _chatBot;
        private ActivityLogger _logger;
        private TaskManager _taskManager;
        private QuizManager _quizManager;

        public MainWindow()
        {
            InitializeComponent();
            InitializeServices();
            LoadTasksIntoList();
            PlayVoiceGreeting();
            UpdateQuizTotal();
        }

        /// <summary>
        /// Initializes all services and logs application start
        /// </summary>
        private void InitializeServices()
        {
            _logger = new ActivityLogger();
            _taskManager = new TaskManager(_logger);
            _quizManager = new QuizManager(_logger);
            _chatBot = new ChatBot(_logger, _taskManager, _quizManager);

            _logger.Log("Application started");
            AddBotMessage("🔒 Hello! I'm your Cybersecurity Assistant. What's your name?");

            // Update quiz total in UI
            QuizTotalText.Text = _quizManager.GetTotalQuestions().ToString();
        }

        /// <summary>
        /// Loads all tasks from JSON file and displays them in the ListBox
        /// </summary>
        private void LoadTasksIntoList()
        {
            var tasks = _taskManager.GetAllTasks();
            TasksListBox.ItemsSource = tasks;
            TasksListBox.Items.Refresh();
        }

        /// <summary>
        /// Updates the quiz total questions display
        /// </summary>
        private void UpdateQuizTotal()
        {
            QuizTotalText.Text = _quizManager.GetTotalQuestions().ToString();
        }

        /// <summary>
        /// Adds a user message bubble to the chat
        /// </summary>
        private void AddUserMessage(string message)
        {
            var border = new Border
            {
                Style = (Style)FindResource("UserBubble"),
                HorizontalAlignment = HorizontalAlignment.Right
            };

            var textBlock = new TextBlock
            {
                Text = message,
                Foreground = Brushes.White,
                TextWrapping = TextWrapping.Wrap,
                MaxWidth = 400
            };

            border.Child = textBlock;
            ChatMessagesPanel.Children.Add(border);
            ScrollToBottom();
        }

        /// <summary>
        /// Adds a bot message bubble to the chat
        /// </summary>
        private void AddBotMessage(string message)
        {
            // Check if message contains quiz content to update UI
            if (message.Contains("QUIZ") || message.Contains("Question"))
            {
                UpdateQuizUIFromMessage(message);
            }

            var border = new Border
            {
                Style = (Style)FindResource("BotBubble"),
                HorizontalAlignment = HorizontalAlignment.Left
            };

            var textBlock = new TextBlock
            {
                Text = message,
                Foreground = Brushes.White,
                TextWrapping = TextWrapping.Wrap,
                MaxWidth = 400
            };

            border.Child = textBlock;
            ChatMessagesPanel.Children.Add(border);
            ScrollToBottom();
        }

        /// <summary>
        /// Updates quiz UI elements based on bot message content
        /// </summary>
        private void UpdateQuizUIFromMessage(string message)
        {
            // Update score display if message contains score info
            if (message.Contains("score"))
            {
                Dispatcher.Invoke(() =>
                {
                    QuizScoreText.Text = _quizManager.GetCurrentScore().ToString();
                });
            }
        }

        /// <summary>
        /// Scrolls the chat view to the bottom
        /// </summary>
        private void ScrollToBottom()
        {
            ChatScrollViewer.ScrollToBottom();
        }

        /// <summary>
        /// Plays the voice greeting WAV file on application start
        /// </summary>
        private void PlayVoiceGreeting()
        {
            try
            {
                string soundPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "greeting.wav");
                if (System.IO.File.Exists(soundPath))
                {
                    using (var player = new SoundPlayer(soundPath))
                    {
                        player.Play();
                    }
                    _logger.Log("Voice greeting played");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("greeting.wav not found");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error playing sound: {ex.Message}");
            }
        }

        /// <summary>
        /// Handles Send button click event
        /// </summary>
        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            ProcessUserInput();
        }

        /// <summary>
        /// Handles Enter key press in the input textbox
        /// </summary>
        private void UserInputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ProcessUserInput();
            }
        }

        /// <summary>
        /// Processes user input, sends to chatbot, and displays response
        /// </summary>
        private void ProcessUserInput()
        {
            string userInput = UserInputTextBox.Text.Trim();
            if (string.IsNullOrEmpty(userInput))
                return;

            // Add user message to chat
            AddUserMessage(userInput);
            UserInputTextBox.Clear();

            // Check if this is a quiz answer (single letter A-D)
            string response;
            if (userInput.Length == 1 && "ABCDabcd".Contains(userInput))
            {
                response = _chatBot.ProcessInput(userInput);
            }
            else
            {
                response = _chatBot.ProcessInput(userInput);
            }

            AddBotMessage(response);

            // Update status bar
            UpdateStatusBar();

            // Refresh task list if any tasks were modified
            LoadTasksIntoList();

            // Update quiz score display
            QuizScoreText.Text = _quizManager.GetCurrentScore().ToString();
        }

        /// <summary>
        /// Updates the status bar with memory count and sentiment
        /// </summary>
        private void UpdateStatusBar()
        {
            try
            {
                MemoryCountLabel.Text = $"{_chatBot.GetMemoryCount()} facts";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating status bar: {ex.Message}");
                MemoryCountLabel.Text = "0 facts";
            }
        }

        // ==================== QUICK TIP BUTTONS ====================

        private void PasswordTipBtn_Click(object sender, RoutedEventArgs e)
        {
            UserInputTextBox.Text = "Tell me about password security";
            ProcessUserInput();
        }

        private void PhishingTipBtn_Click(object sender, RoutedEventArgs e)
        {
            UserInputTextBox.Text = "What is phishing?";
            ProcessUserInput();
        }

        private void ScamTipBtn_Click(object sender, RoutedEventArgs e)
        {
            UserInputTextBox.Text = "How to avoid scams?";
            ProcessUserInput();
        }

        private void PrivacyTipBtn_Click(object sender, RoutedEventArgs e)
        {
            UserInputTextBox.Text = "Privacy tips";
            ProcessUserInput();
        }

        private void TwoFaTipBtn_Click(object sender, RoutedEventArgs e)
        {
            UserInputTextBox.Text = "What is 2FA?";
            ProcessUserInput();
        }

        private void MalwareTipBtn_Click(object sender, RoutedEventArgs e)
        {
            UserInputTextBox.Text = "Malware protection";
            ProcessUserInput();
        }

        // ==================== TASK ASSISTANT METHODS ====================

        /// <summary>
        /// Adds a new task from the Task Assistant tab
        /// </summary>
        private void AddTaskBtn_Click(object sender, RoutedEventArgs e)
        {
            string title = TaskTitleBox.Text.Trim();
            string description = TaskDescBox.Text.Trim();
            string reminder = TaskReminderBox.Text.Trim();

            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Please enter a task title.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string result = _taskManager.AddTask(title, description, reminder);
            MessageBox.Show(result, "Task Assistant", MessageBoxButton.OK, MessageBoxImage.Information);

            // Clear input fields
            TaskTitleBox.Clear();
            TaskDescBox.Clear();
            TaskReminderBox.Clear();

            // Refresh task list
            LoadTasksIntoList();

            // Notify in chat
            AddBotMessage($"📝 I've added a new task: '{title}'");
        }

        /// <summary>
        /// Marks the selected task as complete
        /// </summary>
        private void CompleteTaskBtn_Click(object sender, RoutedEventArgs e)
        {
            var selectedTask = TasksListBox.SelectedItem as CyberTask;
            if (selectedTask == null)
            {
                MessageBox.Show("Please select a task to mark as complete.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string result = _taskManager.MarkTaskComplete(selectedTask.Id);
            MessageBox.Show(result, "Task Assistant", MessageBoxButton.OK, MessageBoxImage.Information);
            LoadTasksIntoList();

            // Notify in chat
            AddBotMessage($"✅ Task '{selectedTask.Title}' has been marked complete!");
        }

        /// <summary>
        /// Deletes the selected task after confirmation
        /// </summary>
        private void DeleteTaskBtn_Click(object sender, RoutedEventArgs e)
        {
            var selectedTask = TasksListBox.SelectedItem as CyberTask;
            if (selectedTask == null)
            {
                MessageBox.Show("Please select a task to delete.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Are you sure you want to delete '{selectedTask.Title}'?", "Confirm Delete",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                string deleteResult = _taskManager.DeleteTask(selectedTask.Id);
                MessageBox.Show(deleteResult, "Task Assistant", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadTasksIntoList();

                // Notify in chat
                AddBotMessage($"🗑️ Task '{selectedTask.Title}' has been deleted.");
            }
        }

        /// <summary>
        /// Handles checkbox click in the task list to mark complete
        /// </summary>
        private void TaskCheckBox_Click(object sender, RoutedEventArgs e)
        {
            var checkbox = sender as System.Windows.Controls.CheckBox;
            var task = checkbox?.DataContext as CyberTask;
            if (task != null)
            {
                _taskManager.MarkTaskComplete(task.Id);
                LoadTasksIntoList();
            }
        }

        // ==================== QUIZ METHODS ====================

        /// <summary>
        /// Handles quiz submit button click - directs user to chat tab
        /// </summary>
        private void QuizSubmitBtn_Click(object sender, RoutedEventArgs e)
        {
            // Get the currently selected answer
            string selectedAnswer = GetSelectedQuizAnswer();

            if (string.IsNullOrEmpty(selectedAnswer))
            {
                MessageBox.Show("Please select an answer (A, B, C, or D).", "Quiz", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Switch to chat tab and send the answer
            var tabControl = FindParent<TabControl>(QuizSubmitBtn);
            if (tabControl != null && tabControl.Items.Count > 0)
            {
                tabControl.SelectedIndex = 0; // Switch to Chat tab
            }

            UserInputTextBox.Text = selectedAnswer;
            ProcessUserInput();
        }

        /// <summary>
        /// Helper method to find parent of a specific type in the visual tree
        /// </summary>
        private static T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            DependencyObject parentObject = System.Windows.Media.VisualTreeHelper.GetParent(child);
            while (parentObject != null && !(parentObject is T))
            {
                parentObject = System.Windows.Media.VisualTreeHelper.GetParent(parentObject);
            }
            return parentObject as T;
        }

        /// <summary>
        /// Gets the selected answer from quiz radio buttons
        /// </summary>
        private string GetSelectedQuizAnswer()
        {
            if (OptionA.IsChecked == true) return "A";
            if (OptionB.IsChecked == true) return "B";
            if (OptionC.IsChecked == true) return "C";
            if (OptionD.IsChecked == true) return "D";
            return string.Empty;
        }

        /// <summary>
        /// Handles next question button click
        /// </summary>
        private void QuizNextBtn_Click(object sender, RoutedEventArgs e)
        {
            // Clear selection
            OptionA.IsChecked = false;
            OptionB.IsChecked = false;
            OptionC.IsChecked = false;
            OptionD.IsChecked = false;

            // Hide next button, show submit button
            QuizSubmitBtn.Visibility = Visibility.Visible;
            QuizNextBtn.Visibility = Visibility.Collapsed;
            QuizFeedbackBorder.Visibility = Visibility.Collapsed;

            // Enable submit button
            QuizSubmitBtn.IsEnabled = true;
        }

        /// <summary>
        /// Handles quiz reset button click
        /// </summary>
        private void QuizResetBtn_Click(object sender, RoutedEventArgs e)
        {
            _quizManager.ResetQuiz();
            QuizScoreText.Text = "0";
            QuizSubmitBtn.Visibility = Visibility.Visible;
            QuizResetBtn.Visibility = Visibility.Collapsed;
            QuizFeedbackBorder.Visibility = Visibility.Collapsed;
            OptionA.IsChecked = false;
            OptionB.IsChecked = false;
            OptionC.IsChecked = false;
            OptionD.IsChecked = false;

            AddBotMessage("🔄 Quiz has been reset! Type 'start quiz' in the chat to play again.");
        }

        /// <summary>
        /// Displays the current quiz question in the Quiz tab
        /// </summary>
        public void DisplayCurrentQuizQuestion()
        {
            var question = _quizManager.GetCurrentQuestion();
            if (question == null) return;

            Dispatcher.Invoke(() =>
            {
                QuizQuestionText.Text = question.Question;

                // Set option texts
                if (question.Options.Count >= 1) OptionA.Content = $"A. {question.Options[0]}";
                if (question.Options.Count >= 2) OptionB.Content = $"B. {question.Options[1]}";
                if (question.Options.Count >= 3) OptionC.Content = $"C. {question.Options[2]}";
                if (question.Options.Count >= 4) OptionD.Content = $"D. {question.Options[3]}";

                // Clear any previous feedback
                QuizFeedbackBorder.Visibility = Visibility.Collapsed;
                QuizSubmitBtn.IsEnabled = true;
                QuizSubmitBtn.Visibility = Visibility.Visible;
                QuizNextBtn.Visibility = Visibility.Collapsed;
            });
        }

        /// <summary>
        /// Shows quiz feedback in the Quiz tab
        /// </summary>
        public void ShowQuizFeedback(string feedback, bool isCorrect)
        {
            Dispatcher.Invoke(() =>
            {
                QuizFeedbackText.Text = feedback;
                QuizFeedbackText.Foreground = isCorrect ? Brushes.LightGreen : Brushes.Orange;
                QuizFeedbackBorder.Visibility = Visibility.Visible;
                QuizScoreText.Text = _quizManager.GetCurrentScore().ToString();

                if (_quizManager.IsFinished())
                {
                    QuizSubmitBtn.Visibility = Visibility.Collapsed;
                    QuizResetBtn.Visibility = Visibility.Visible;
                }
                else
                {
                    QuizSubmitBtn.Visibility = Visibility.Collapsed;
                    QuizNextBtn.Visibility = Visibility.Visible;
                    QuizNextBtn.IsEnabled = true;
                }
            });
        }
    }
}