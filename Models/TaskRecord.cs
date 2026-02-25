using System;

namespace ReportMaster.Models
{
    /// Запись о задаче
    public class TaskRecord : Record
    {
        public bool IsCompleted { get; set; }
        public DateTime DueDate { get; set; }

        public string Status => IsCompleted ? "Выполнено" : "В работе";

        public TaskRecord()
        {
            Category = "Работа";
            DueDate = DateTime.Now.AddDays(1);
        }
    }
}