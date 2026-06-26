using System;
using System.Collections.Generic;
using System.Linq;

namespace MemoryRecall
{
    public class ActivityLogger
    {
        // A private list to temporarily store the logs while the app is running
        private List<string> activities = new List<string>();

        // Adds a new action to the log with a timestamp
        public void Log(string action)
        {
            activities.Add($"{DateTime.Now:HH:mm:ss} - {action}");
        }

        // Uses LINQ to grab only the 10 most recent actions so the UI doesn't get cluttered
        public List<string> GetRecentActivities()
        {
            int count = activities.Count;
            int take = Math.Min(10, count);
            return activities.Skip(count - take).ToList();
        }

        // Retrieves the entire session history if needed
        public List<string> GetAllActivities()
        {
            return activities;
        }
    }
}