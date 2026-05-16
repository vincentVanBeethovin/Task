using System;
using System.Collections.Generic;
using System.Text;

namespace StretchApp.src.repositories
{
    
    public class TaskRepository
    {
      
        private static List<models.Task> _tasks = new List<models.Task>();

        public List<models.Task> FetchAll() => _tasks;

        public void Insert(models.Task task) => _tasks.Add(task);

        public void Remove(models.Task task) => _tasks.Remove(task);

    }
}
