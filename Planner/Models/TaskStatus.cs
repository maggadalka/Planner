using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Planner.Models
{
    // перечисление статусов задачи
    public enum TaskStatus
    {
        Запланировано = 0,
        ВПроцессе = 1,
        Выполнено = 2,
        Отложено = 3
    }
}
