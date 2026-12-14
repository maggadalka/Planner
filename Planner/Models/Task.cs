using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Planner.Models
{
    // Класс задачи описывает какие данные хранит каждая задача
    public class Task
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime DueDate { get; set; }

        public Priority Priority { get; set; }

        public TaskStatus Status { get; set; }

        // конструктор
        public Task()
        {
            Status = TaskStatus.Запланировано;
            Priority = Priority.Средний;
            DueDate = DateTime.Now.AddDays(7); // по умолчанию через неделю
        }

        // конструктор с параметрами создаёт задачу с конкретными значениями
        public Task(int id, string title, string description, DateTime dueDate, Priority priority)
        {
            Id = id;
            Title = title;
            Description = description;
            DueDate = dueDate;
            Priority = priority;
            Status = TaskStatus.Запланировано;
        }

        // метод меняет статус задачи на "Выполнено"
        public void MarkAsCompleted()
        {
            Status = TaskStatus.Выполнено;
        }

        // метод меняет статус задачи на "Отложено"
        public void MarkAsPostponed()
        {
            Status = TaskStatus.Отложено;
        }

        // метод возвращает текстовое описание задачи
        public override string ToString()
        {
            return $"{Title} [{Priority}] — {Status} (до {DueDate:dd.MM.yyyy})";
        }
    }
}
