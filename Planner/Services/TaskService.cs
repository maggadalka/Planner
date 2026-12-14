using Planner.Interfaces;
using Planner.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;


namespace Planner.Services
{
    // сервис для управления задачами
    public class TaskService : ITaskService
    {
        private List<Task> _tasks;

        private string _filePath;

        private int _nextId;

        // конструктор создаёт сервис с указанием пути к файлу
        public TaskService(string filePath)
        {
            _filePath = filePath;
            _tasks = new List<Task>();
            _nextId = 1;
        }

        // загрузить задачи из файла при запуске программы
        public void LoadTasks()
        {
            if (File.Exists(_filePath))
            {
                try
                {
                    string json = File.ReadAllText(_filePath);

                    if (!string.IsNullOrWhiteSpace(json))
                    {
                        var loadedTasks = JsonSerializer.Deserialize<List<Task>>(json);

                        if (loadedTasks != null)
                        {
                            _tasks = loadedTasks;
                            _nextId = _tasks.Count > 0 ? _tasks.Max(t => t.Id) + 1 : 1;
                            return; 
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Ошибка загрузки: {ex.Message}");
                }
            }

            _tasks = new List<Task>();
            _nextId = 1;
        }

        // сохранить задачи в файл
        public void SaveTasks()
        {
            string json = JsonSerializer.Serialize(_tasks, new JsonSerializerOptions
            {
                WriteIndented = true 
            });

            File.WriteAllText(_filePath, json);
        }

        // получить все задачи
        public List<Task> GetAllTasks()
        {
            if (_tasks == null)
            {
                _tasks = new List<Task>();
            }
            return _tasks;
        }

        // добавить новую задачу
        public void AddTask(string title, string description, DateTime dueDate, Priority priority)
        {
            var task = new Task(_nextId, title, description, dueDate, priority);
            _tasks.Add(task);
            _nextId++; 
        }

        // удалить задачу по ID
        public void RemoveTask(int taskId)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == taskId);

            if (task != null)
            {
                _tasks.Remove(task);
            }
        }

        // обновить существующую задачу
        public void UpdateTask(int taskId, string title, string description, DateTime dueDate, Priority priority)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == taskId);

            if (task != null)
            {
                task.Title = title;
                task.Description = description;
                task.DueDate = dueDate;
                task.Priority = priority;
            }
        }

        // изменить статус задачи
        public void UpdateTaskStatus(int taskId, TaskStatus newStatus)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == taskId);

            if (task != null)
            {
                if (newStatus == TaskStatus.Выполнено)
                {
                    task.MarkAsCompleted();
                }
                else if (newStatus == TaskStatus.Отложено)
                {
                    task.MarkAsPostponed();
                }
                else
                {
                    task.Status = newStatus;
                }
            }
        }

        // отфильтровать задачи по статусу
        public List<Task> FilterByStatus(TaskStatus status)
        {
            return _tasks.Where(t => t.Status == status).ToList();
        }

        // отсортировать задачи по дате
        public List<Task> SortByDate(bool ascending = true)
        {
            if (ascending)
            {
                return _tasks.OrderBy(t => t.DueDate).ToList();
            }
            else
            {
                return _tasks.OrderByDescending(t => t.DueDate).ToList();
            }
        }

        // отсортировать задачи по приоритету
        public List<Task> SortByPriority(bool ascending = true)
        {
            if (ascending)
            {
                return _tasks.OrderBy(t => t.Priority).ToList();
            }
            else
            {
                return _tasks.OrderByDescending(t => t.Priority).ToList();
            }
        }
    }
}
