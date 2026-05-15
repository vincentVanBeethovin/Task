using StretchApp.src.models;
using StretchApp.src.repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace StretchApp.src.services
{
    public class TaskService
    {
        private TaskRepository _repository = new TaskRepository();

        public List<models.Task> GetAllTasks()
        {
           
            return _repository.FetchAll();
        }

        public void AddTask(models.Task task)
        {
            _repository.Insert(task);
        }

        public void DeleteTask(models.Task task)
        {
           
            _repository.Remove(task);
        }

        public List<models.Task> FilterByPriority(string priority)
        {
            return _repository.FetchAll()
                .Where(t => t.Priority == priority)
                .ToList();
        }

        public List<models.Task> SearchTasks(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return _repository.FetchAll();

            keyword = keyword.ToLower();
            return _repository.FetchAll().Where(t =>
                t.Title.ToLower().Contains(keyword) ||
                t.Notes.ToLower().Contains(keyword)
            ).ToList();
        }
    }
}
