using System;

namespace MemoryRecall
{
    public class CyberTask
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? Reminder { get; set; }
        public bool IsCompleted { get; set; }

        // This controls how the task looks inside the ListBox!
        public override string ToString()
        {
            string status = IsCompleted ? "✅ [DONE]" : "⏳ [PENDING]";
            string date = Reminder.HasValue ? Reminder.Value.ToShortDateString() : "No Deadline";

            return $"{status} {Title} (Due: {date})";
        }
    }
}