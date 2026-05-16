using StretchApp.src.models;
using StretchApp.src.repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StretchApp.src.services
{
    public class TaskService
    {
        private static readonly TaskService _instance = new TaskService();
        public static TaskService Instance => _instance;

        private readonly TaskRepository _repository = new TaskRepository();

        private TaskService() { }

        public List<src.models.Task> GetAllTasks()
        {
            return _repository.FetchAll();
        }

        public void AddTask(src.models.Task task)
        {
            _repository.Insert(task);
        }

        public void DeleteTask(src.models.Task task)
        {
            _repository.Remove(task);
        }

        public List<src.models.Task> FilterByPriority(string priority)
        {
            return _repository.FetchAll()
                .Where(t => t.Priority == priority)
                .ToList();
        }

        public List<src.models.Task> SearchTasks(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return _repository.FetchAll();

            keyword = keyword.ToLower();
            return _repository.FetchAll().Where(t =>
                t.Title.ToLower().Contains(keyword) ||
                (t.Notes != null && t.Notes.ToLower().Contains(keyword))
            ).ToList();
        }
    }
}