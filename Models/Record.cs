using System;

namespace ReportMaster.Models
{
    /// Базовый класс для всех типов записей
    public abstract class Record
    {
        private static int _lastId = 0;

        public int Id { get; set; }
        public string Title { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }

        protected Record()
        {
            Id = GenerateId();
            Date = DateTime.Now;
        }

        private static int GenerateId()
        {
            return ++_lastId;
        }

        public static void UpdateLastId(int id)
        {
            if (id > _lastId)
                _lastId = id;
        }
    }
}