using System.Collections.Generic;
using System.Linq;

namespace MemoryRecall
{
    public class TaskManager
    {
        private List<CyberTask> tasks =
            new List<CyberTask>();

        public void AddTask(CyberTask task)
        {
            tasks.Add(task);
        }

        public List<CyberTask> GetTasks()
        {
            return tasks;
        }

        public void CompleteTask(int index)
        {
            if (index >= 0 &&
                index < tasks.Count)
            {
                tasks[index].IsCompleted = true;
            }
        }

        public void DeleteTask(int index)
        {
            if (index >= 0 &&
                index < tasks.Count)
            {
                tasks.RemoveAt(index);
            }
        }

        public int TotalTasks()
        {
            return tasks.Count;
        }

        public int CompletedTasks()
        {
            return tasks.Count(t => t.IsCompleted);
        }
    }
}