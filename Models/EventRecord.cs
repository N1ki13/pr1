using System;

namespace ReportMaster.Models
{
    /// Запись о событии
    public class EventRecord : Record
    {
        public string Location { get; set; }
        public bool NeedReminder { get; set; }

        public string ReminderText => NeedReminder ? "Да" : "Нет";

        public EventRecord()
        {
            Category = "Праздник";
            Location = "Не указано";
        }
    }
}