using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using ReportMaster.Models;

namespace ReportMaster.Services
{
    /// Класс для управления данными (загрузка и сохранение в JSON)
    public static class DataManager
    {
        // Путь к папке с данными в папке проекта
        private static readonly string DataFolder = Path.Combine(
            Application.StartupPath,  // Папка где находится .exe файл
            "Data");                   // Папка "Data" внутри папки с программой

        // Пути к файлам для каждого типа записей
        private static readonly string FinanceFile = Path.Combine(DataFolder, "finances.json");
        private static readonly string TasksFile = Path.Combine(DataFolder, "tasks.json");
        private static readonly string EventsFile = Path.Combine(DataFolder, "events.json");

        // Списки для хранения данных в памяти программы
        public static List<FinanceRecord> Finances { get; private set; } = new List<FinanceRecord>();
        public static List<TaskRecord> Tasks { get; private set; } = new List<TaskRecord>();
        public static List<EventRecord> Events { get; private set; } = new List<EventRecord>();

        /// Статический конструктор - вызывается автоматически при первом обращении к классу
        static DataManager()
        {
            // Создаем папку для данных, если её нет
            if (!Directory.Exists(DataFolder))
                Directory.CreateDirectory(DataFolder);

            // Загружаем все данные при старте программы
            LoadAllData();
        }

        /// Загружает все данные из JSON файлов
        public static void LoadAllData()
        {
            // Загружаем данные из каждого файла
            Finances = LoadData<FinanceRecord>(FinanceFile);
            Tasks = LoadData<TaskRecord>(TasksFile);
            Events = LoadData<EventRecord>(EventsFile);

            // Добавляем тестовые данные, если списки пустые (при первом запуске)
            if (!Finances.Any())
            {
                Finances.Add(new FinanceRecord { Title = "Зарплата", Category = "Доход", Amount = 50000, Date = DateTime.Now });
                Finances.Add(new FinanceRecord { Title = "Продукты", Category = "Расход", Amount = -3500, Date = DateTime.Now });
                Finances.Add(new FinanceRecord { Title = "Аренда", Category = "Расход", Amount = -15000, Date = DateTime.Now });
                Finances.Add(new FinanceRecord { Title = "Фриланс", Category = "Доход", Amount = 8000, Date = DateTime.Now });
            }

            if (!Tasks.Any())
            {
                Tasks.Add(new TaskRecord { Title = "Сдать отчет", Category = "Работа", IsCompleted = false, DueDate = DateTime.Now.AddDays(2) });
                Tasks.Add(new TaskRecord { Title = "Купить хлеб", Category = "Дом", IsCompleted = true, DueDate = DateTime.Now });
                Tasks.Add(new TaskRecord { Title = "Позвонить маме", Category = "Личное", IsCompleted = false, DueDate = DateTime.Now.AddDays(1) });
                Tasks.Add(new TaskRecord { Title = "Зарядить ноутбук", Category = "Работа", IsCompleted = true, DueDate = DateTime.Now });
            }

            if (!Events.Any())
            {
                Events.Add(new EventRecord { Title = "День рождения", Category = "Праздник", Location = "Ресторан", NeedReminder = true, Date = DateTime.Now.AddDays(5) });
                Events.Add(new EventRecord { Title = "Собеседование", Category = "Работа", Location = "Онлайн", NeedReminder = true, Date = DateTime.Now.AddDays(1) });
                Events.Add(new EventRecord { Title = "Встреча с друзьями", Category = "Личное", Location = "Кафе", NeedReminder = false, Date = DateTime.Now.AddDays(3) });
                Events.Add(new EventRecord { Title = "Поход к врачу", Category = "Здоровье", Location = "Поликлиника", NeedReminder = true, Date = DateTime.Now.AddDays(7) });
            }

            // Находим максимальный ID среди всех записей
            int maxId = 0;
            if (Finances.Any()) maxId = Math.Max(maxId, Finances.Max(f => f.Id));
            if (Tasks.Any()) maxId = Math.Max(maxId, Tasks.Max(t => t.Id));
            if (Events.Any()) maxId = Math.Max(maxId, Events.Max(e => e.Id));

            // Обновляем счетчик ID, чтобы новые записи получали следующие номера
            if (maxId > 0)
            {
                Record.UpdateLastId(maxId);
            }
        }

        /// Сохраняет все данные в JSON файлы
        public static void SaveAllData()
        {
            SaveData(FinanceFile, Finances);
            SaveData(TasksFile, Tasks);
            SaveData(EventsFile, Events);
        }

        /// Загружает данные из конкретного JSON файла
        /// <typeparam name="T">Тип записей (Финансы, Задачи или События)</typeparam>
        /// <param name="filePath">Путь к файлу</param>
        /// <returns>Список записей</returns>
        private static List<T> LoadData<T>(string filePath)
        {
            // Если файл не существует, возвращаем пустой список
            if (!File.Exists(filePath))
                return new List<T>();

            try
            {
                // Читаем JSON из файла
                string json = File.ReadAllText(filePath);
                // Превращаем JSON обратно в список объектов
                return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных из файла {filePath}: {ex.Message}");
                return new List<T>();
            }
        }

        /// Сохраняет данные в конкретный JSON файл
        /// <typeparam name="T">Тип записей</typeparam>
        /// <param name="filePath">Путь к файлу</param>
        /// <param name="data">Список записей для сохранения</param>
        private static void SaveData<T>(string filePath, List<T> data)
        {
            try
            {
                // Настройки JSON для красивого форматирования
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,  // Делает JSON читабельным (с отступами)
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping // Сохраняет русские буквы
                };

                // Превращаем список в JSON строку
                string json = JsonSerializer.Serialize(data, options);
                // Записываем JSON в файл
                File.WriteAllText(filePath, json);

                // Показываем сообщение что файл сохранен (для отладки)
                MessageBox.Show($"✅ Данные сохранены в папку с проектом:\n{filePath}\n\n" +
                               $"Размер файла: {new FileInfo(filePath).Length} байт",
                               "Сохранение данных",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка сохранения данных в файл {filePath}:\n{ex.Message}",
                               "Ошибка",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
            }
        }

        /// Добавляет финансовую запись и сохраняет изменения
        public static void AddFinance(FinanceRecord record)
        {
            Finances.Add(record);
            SaveAllData(); // Сразу сохраняем в файл
        }

        /// Добавляет задачу и сохраняет изменения
        public static void AddTask(TaskRecord record)
        {
            Tasks.Add(record);
            SaveAllData();
        }

        /// Добавляет событие и сохраняет изменения
        public static void AddEvent(EventRecord record)
        {
            Events.Add(record);
            SaveAllData();
        }

        /// Удаляет финансовую запись и сохраняет изменения
        public static void DeleteFinance(FinanceRecord record)
        {
            Finances.Remove(record);
            SaveAllData();
        }

        /// Удаляет задачу и сохраняет изменения
        public static void DeleteTask(TaskRecord record)
        {
            Tasks.Remove(record);
            SaveAllData();
        }

        /// Удаляет событие и сохраняет изменения
        public static void DeleteEvent(EventRecord record)
        {
            Events.Remove(record);
            SaveAllData();
        }
    }
}