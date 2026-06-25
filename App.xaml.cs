using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace CyberSecurityChatbot
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Called when the application starts
        /// </summary>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Set up unhandled exception handling
            SetupExceptionHandling();

            // Initialize application settings
            InitializeApplicationSettings();

            // Log application startup
            LogApplicationStart();

            // Set process priority
            SetProcessPriority();
        }

        /// <summary>
        /// Sets up global exception handling
        /// </summary>
        private void SetupExceptionHandling()
        {
            // Handle UI thread exceptions
            DispatcherUnhandledException += App_DispatcherUnhandledException;

            // Handle non-UI thread exceptions
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            // Handle task exceptions
            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
        }

        /// <summary>
        /// Handles unhandled UI thread exceptions
        /// </summary>
        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            LogError("Unhandled UI Exception", e.Exception);

            MessageBox.Show($"An unexpected error occurred:\n\n{e.Exception.Message}\n\nThe application will continue running.",
                "Error", MessageBoxButton.OK, MessageBoxImage.Warning);

            e.Handled = true;
        }

        /// <summary>
        /// Handles unhandled non-UI thread exceptions
        /// </summary>
        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var exception = e.ExceptionObject as Exception;
            LogError("Unhandled Domain Exception", exception);

            if (e.IsTerminating)
            {
                MessageBox.Show($"A fatal error occurred:\n\n{exception?.Message}\n\nThe application will now close.",
                    "Fatal Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Handles unobserved task exceptions
        /// </summary>
        private void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            LogError("Unobserved Task Exception", e.Exception);
            e.SetObserved();
        }

        /// <summary>
        /// Initializes application settings
        /// </summary>
        private void InitializeApplicationSettings()
        {
            try
            {
                // Set current directory to application base directory
                Environment.CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;

                // Set application culture
                System.Globalization.CultureInfo.DefaultThreadCurrentCulture =
                    System.Globalization.CultureInfo.InvariantCulture;
                System.Globalization.CultureInfo.DefaultThreadCurrentUICulture =
                    System.Globalization.CultureInfo.InvariantCulture;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error initializing application settings: {ex.Message}");
            }
        }

        /// <summary>
        /// Logs application start information
        /// </summary>
        private void LogApplicationStart()
        {
            try
            {
                string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app_startup.log");
                string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Application Started - Version: {GetApplicationVersion()}";
                File.AppendAllText(logPath, logEntry + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error logging application start: {ex.Message}");
            }
        }

        /// <summary>
        /// Logs an error to the error log file
        /// </summary>
        private void LogError(string errorType, Exception exception)
        {
            try
            {
                string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "error.log");
                string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {errorType}: {exception?.Message}\n" +
                                 $"Stack Trace: {exception?.StackTrace}\n{new string('-', 80)}";
                File.AppendAllText(logPath, logEntry + Environment.NewLine);
            }
            catch
            {
                // Silent fail - can't log the logging error
            }
        }

        /// <summary>
        /// Gets the application version
        /// </summary>
        private string GetApplicationVersion()
        {
            try
            {
                var version = Assembly.GetExecutingAssembly().GetName().Version;
                return version?.ToString() ?? "1.0.0.0";
            }
            catch
            {
                return "Unknown";
            }
        }

        /// <summary>
        /// Sets the process priority
        /// </summary>
        private void SetProcessPriority()
        {
            try
            {
                using (var process = Process.GetCurrentProcess())
                {
                    process.PriorityClass = ProcessPriorityClass.Normal;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error setting process priority: {ex.Message}");
            }
        }

        /// <summary>
        /// Called when the application exits
        /// </summary>
        protected override void OnExit(ExitEventArgs e)
        {
            try
            {
                // Log application exit
                string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app_startup.log");
                string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Application Exited - Exit Code: {e.ApplicationExitCode}";
                File.AppendAllText(logPath, logEntry + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error logging application exit: {ex.Message}");
            }

            base.OnExit(e);
        }

        /// <summary>
        /// Handles application session ending (user logout, shutdown)
        /// </summary>
        protected override void OnSessionEnding(SessionEndingCancelEventArgs e)
        {
            base.OnSessionEnding(e);

            // Prompt user to save data if needed
            var result = MessageBox.Show("The application is about to close. Any unsaved changes may be lost.\n\nDo you want to save before closing?",
                "Session Ending", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);

            if (result == MessageBoxResult.Cancel)
            {
                e.Cancel = true;
            }
        }

        /// <summary>
        /// Gets the application data directory path
        /// </summary>
        public static string GetAppDataDirectory()
        {
            string appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "CyberSecurityChatbot");

            if (!Directory.Exists(appDataPath))
            {
                Directory.CreateDirectory(appDataPath);
            }

            return appDataPath;
        }

        /// <summary>
        /// Cleans up temporary files on application startup
        /// </summary>
        private void CleanupTempFiles()
        {
            try
            {
                string tempPath = Path.GetTempPath();
                var tempFiles = Directory.GetFiles(tempPath, "CyberSecurityChatbot_*.tmp");

                foreach (var file in tempFiles)
                {
                    try
                    {
                        File.Delete(file);
                    }
                    catch
                    {
                        // Skip files that are in use
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error cleaning temp files: {ex.Message}");
            }
        }
    }
}