using System;
using System.Collections.Generic;
using CybersecurityChatbot.Models;

namespace CybersecurityChatbot.Services
{
    public class TaskManager
    {
        private TaskStorageHelper _storage;
        private ActivityLogger _logger;

        public TaskManager(ActivityLogger logger)
        {
            _storage = new TaskStorageHelper();
            _logger = logger;
        }

        public string AddTask(string title, string description, string reminder = "")
        {
            if (string.IsNullOrWhiteSpace(title))
                return "❌ Task title cannot be empty.";

            _storage.AddTask(title, description, reminder);
            _logger.Log($"Task added: '{title}'" + (string.IsNullOrEmpty(reminder) ? "" : $" (Reminder: {reminder})"));

            return $"✅ Task '{title}' added successfully!";
        }

        public List<CyberTask> GetAllTasks()
        {
            return _storage.LoadTasks();
        }

        public string MarkTaskComplete(int id)
        {
            var tasks = _storage.LoadTasks();
            var task = tasks.Find(t => t.Id == id);

            if (task == null)
                return "❌ Task not found.";

            if (_storage.MarkAsComplete(id))
            {
                _logger.Log($"Task marked complete: '{task.Title}'");
                return $"✅ Task '{task.Title}' marked as complete!";
            }

            return "❌ Failed to mark task as complete.";
        }

        public string DeleteTask(int id)
        {
            var tasks = _storage.LoadTasks();
            var task = tasks.Find(t => t.Id == id);

            if (task == null)
                return "❌ Task not found.";

            if (_storage.DeleteTask(id))
            {
                _logger.Log($"Task deleted: '{task.Title}'");
                return $"🗑️ Task '{task.Title}' has been deleted.";
            }

            return "❌ Failed to delete task.";
        }
    }
}