using System;
using System.Collections.Generic;
using Planner.Models;

namespace Planner.Interfaces
{
    public interface ITaskService
    {
        void LoadTasks();

        void SaveTasks();

        List<Task> GetAllTasks();

        void AddTask(string title, string description, DateTime dueDate, Priority priority);

        void RemoveTask(int taskId);

        void UpdateTaskStatus(int taskId, TaskStatus newStatus);

        List<Task> FilterByStatus(TaskStatus status);

        List<Task> SortByDate(bool ascending = true);

        List<Task> SortByPriority(bool ascending = true);

        void UpdateTask(int taskId, string title, string description, DateTime dueDate, Priority priority);
    }
}