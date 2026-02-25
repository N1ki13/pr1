using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ReportMaster.Models;
using ReportMaster.Services;

namespace ReportMaster
{
    public partial class MainForm : Form
    {
        // Типы записей, соответствующие вкладкам
        private enum RecordType { Finances, Tasks, Events }

        // Какая вкладка сейчас открыта (по умолчанию Финансы)
        private RecordType currentRecordType = RecordType.Finances;

        // Выбранный фильтр по категории (по умолчанию показать все)
        private string currentCategoryFilter = "Все";

        // Элементы управления на форме
        private DataGridView dgvFinances;      // Таблица для финансов
        private DataGridView dgvTasks;         // Таблица для задач
        private DataGridView dgvEvents;        // Таблица для событий
        private Button btnAdd;                  // Кнопка "Добавить"
        private Button btnDelete;               // Кнопка "Удалить"
        private Button btnExport;                // Кнопка "Экспорт"
        private ComboBox cmbCategoryFilter;      // Список для фильтра по категориям
        private Label lblTotals;                  // Текст с итогами
        private TabControl tabControl;            // Вкладки
        private Panel mainPanel;                   // Главная панель

        // Конструктор - вызывается при создании формы
        public MainForm()
        {
            InitializeComponent();               // Создаем все кнопки и таблицы
            ConfigureColumnsForCurrentTab();      // Настраиваем колонки для текущей вкладки
            LoadCategories();                     // Загружаем категории в фильтр
            UpdateDataGridView();                  // Заполняем таблицу данными
            UpdateTotals();                         // Обновляем итоги
        }

        // Создание всех элементов на форме (кнопки, таблицы, панели)
        private void InitializeComponent()
        {
            // Настройки главного окна
            this.Text = "ReportMaster - Мастер отчётов";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Главная панель, которая заполняет всё окно
            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0)
            };

            // Верхняя панель с кнопками
            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                Padding = new Padding(5),
                BackColor = Color.WhiteSmoke
            };

            // Кнопка "Добавить"
            btnAdd = new Button
            {
                Text = "Добавить",
                Location = new Point(5, 10),
                Size = new Size(100, 30),
                BackColor = Color.LightGreen,
                FlatStyle = FlatStyle.Flat
            };
            btnAdd.Click += BtnAdd_Click; // Что делать при нажатии

            // Кнопка "Удалить"
            btnDelete = new Button
            {
                Text = "Удалить",
                Location = new Point(110, 10),
                Size = new Size(100, 30),
                BackColor = Color.LightCoral,
                FlatStyle = FlatStyle.Flat
            };
            btnDelete.Click += BtnDelete_Click;

            // Кнопка "Экспорт в CSV"
            btnExport = new Button
            {
                Text = "Экспорт в CSV",
                Location = new Point(215, 10),
                Size = new Size(120, 30),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat
            };
            btnExport.Click += BtnExport_Click;

            // Надпись "Категория"
            var lblFilter = new Label
            {
                Text = "Категория:",
                Location = new Point(350, 15),
                Size = new Size(70, 20),
                TextAlign = ContentAlignment.MiddleRight
            };

            // Выпадающий список для фильтра по категориям
            cmbCategoryFilter = new ComboBox
            {
                Location = new Point(425, 12),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList // Только выбор из списка
            };
            cmbCategoryFilter.SelectedIndexChanged += CmbCategoryFilter_SelectedIndexChanged;

            // Добавляем все кнопки на верхнюю панель
            topPanel.Controls.AddRange(new Control[] { btnAdd, btnDelete, btnExport, lblFilter, cmbCategoryFilter });

            // Создаем вкладки
            tabControl = new TabControl
            {
                Dock = DockStyle.Fill, // Занимает всё место между верхней и нижней панелью
                ItemSize = new Size(80, 25)
            };

            // Добавляем три вкладки
            tabControl.TabPages.Add("Финансы");
            tabControl.TabPages.Add("Задачи");
            tabControl.TabPages.Add("События");
            tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged; // Что делать при смене вкладки

            // Создаем таблицы для каждой вкладки
            dgvFinances = CreateDataGridView();
            dgvTasks = CreateDataGridView();
            dgvEvents = CreateDataGridView();

            // Помещаем таблицы на соответствующие вкладки
            tabControl.TabPages[0].Controls.Add(dgvFinances);
            tabControl.TabPages[1].Controls.Add(dgvTasks);
            tabControl.TabPages[2].Controls.Add(dgvEvents);

            // Нижняя панель с итогами
            var bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                BackColor = Color.LightGray,
                Padding = new Padding(10)
            };

            // Текст с итогами
            lblTotals = new Label
            {
                Text = "Итоги: ",
                Location = new Point(10, 10),
                Size = new Size(300, 20),
                Font = new Font("Arial", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            bottomPanel.Controls.Add(lblTotals);

            // Собираем всё вместе: снизу панель с итогами, потом вкладки, потом сверху кнопки
            mainPanel.Controls.Add(bottomPanel);
            mainPanel.Controls.Add(tabControl);
            mainPanel.Controls.Add(topPanel);

            // Добавляем главную панель на форму
            this.Controls.Add(mainPanel);

            // Контекстное меню (появляется при правом клике на таблице)
            var contextMenu = new ContextMenuStrip();
            var deleteMenuItem = new ToolStripMenuItem("Удалить");
            deleteMenuItem.Click += BtnDelete_Click; // При нажатии удаляем запись
            contextMenu.Items.Add(deleteMenuItem);

            // Добавляем контекстное меню ко всем таблицам
            dgvFinances.ContextMenuStrip = contextMenu;
            dgvTasks.ContextMenuStrip = contextMenu;
            dgvEvents.ContextMenuStrip = contextMenu;

            // При двойном клике по ячейке открываем редактирование
            dgvFinances.CellDoubleClick += Dgv_CellDoubleClick;
            dgvTasks.CellDoubleClick += Dgv_CellDoubleClick;
            dgvEvents.CellDoubleClick += Dgv_CellDoubleClick;

            // Включаем обработку нажатий клавиш на форме
            this.KeyPreview = true;
            this.KeyDown += MainForm_KeyDown;
        }

        // Создает и настраивает новую таблицу с одинаковыми для всех вкладок настройками
        private DataGridView CreateDataGridView()
        {
            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,                    // Растягивается на всю доступную область
                AllowUserToAddRows = false,                // Запрещаем пользователю добавлять строки
                AllowUserToDeleteRows = false,             // Запрещаем пользователю удалять строки
                ReadOnly = true,                            // Только для чтения
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, // Выделяется вся строка
                MultiSelect = false,                        // Нельзя выбрать несколько строк
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, // Колонки растягиваются
                BackgroundColor = Color.White,
                RowHeadersVisible = false,                  // Не показываем заголовки строк
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                BorderStyle = BorderStyle.Fixed3D,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.LightGray,
                Font = new Font("Segoe UI", 10)
            };

            // Настройка заголовков колонок (шапки таблицы)
            dgv.EnableHeadersVisualStyles = false;         // Отключаем стандартные стили Windows
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 40;

            // Настройка выделенных ячеек
            dgv.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.RowTemplate.Height = 30; // Высота строк

            return dgv;
        }

        // Настраивает колонки в таблице в зависимости от того, какая вкладка открыта
        private void ConfigureColumnsForCurrentTab()
        {
            DataGridView dgv = GetCurrentDataGridView();
            dgv.Columns.Clear(); // Удаляем старые колонки

            // Для каждого типа записей - свои колонки
            switch (currentRecordType)
            {
                case RecordType.Finances:
                    // Для финансов: ID, Название, Категория, Дата, Сумма
                    dgv.Columns.Add("Id", "ID");
                    dgv.Columns.Add("Title", "Название");
                    dgv.Columns.Add("Category", "Категория");
                    dgv.Columns.Add("Date", "Дата");
                    dgv.Columns.Add("Amount", "Сумма");

                    // Настройка ширины колонок (FillWeight - пропорции)
                    dgv.Columns["Id"].FillWeight = 5;
                    dgv.Columns["Title"].FillWeight = 40;
                    dgv.Columns["Category"].FillWeight = 15;
                    dgv.Columns["Date"].FillWeight = 15;
                    dgv.Columns["Amount"].FillWeight = 25;

                    // Сумму выравниваем по правому краю и делаем жирной
                    dgv.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgv.Columns["Amount"].DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    break;

                case RecordType.Tasks:
                    // Для задач: ID, Название, Категория, Дата создания, Статус, Срок
                    dgv.Columns.Add("Id", "ID");
                    dgv.Columns.Add("Title", "Название");
                    dgv.Columns.Add("Category", "Категория");
                    dgv.Columns.Add("Date", "Дата создания");
                    dgv.Columns.Add("Status", "Статус");
                    dgv.Columns.Add("DueDate", "Срок");

                    dgv.Columns["Id"].FillWeight = 5;
                    dgv.Columns["Title"].FillWeight = 30;
                    dgv.Columns["Category"].FillWeight = 15;
                    dgv.Columns["Date"].FillWeight = 15;
                    dgv.Columns["Status"].FillWeight = 20;
                    dgv.Columns["DueDate"].FillWeight = 15;

                    // Статус выравниваем по центру
                    dgv.Columns["Status"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    break;

                case RecordType.Events:
                    // Для событий: ID, Название, Категория, Дата, Место, Напомнить
                    dgv.Columns.Add("Id", "ID");
                    dgv.Columns.Add("Title", "Название");
                    dgv.Columns.Add("Category", "Категория");
                    dgv.Columns.Add("Date", "Дата");
                    dgv.Columns.Add("Location", "Место");
                    dgv.Columns.Add("Reminder", "Напомнить");

                    dgv.Columns["Id"].FillWeight = 5;
                    dgv.Columns["Title"].FillWeight = 30;
                    dgv.Columns["Category"].FillWeight = 15;
                    dgv.Columns["Date"].FillWeight = 15;
                    dgv.Columns["Location"].FillWeight = 25;
                    dgv.Columns["Reminder"].FillWeight = 10;

                    // Напоминание выравниваем по центру
                    dgv.Columns["Reminder"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    break;
            }
        }

        // Возвращает таблицу, которая сейчас активна (в зависимости от открытой вкладки)
        private DataGridView GetCurrentDataGridView()
        {
            switch (currentRecordType)
            {
                case RecordType.Finances: return dgvFinances;
                case RecordType.Tasks: return dgvTasks;
                case RecordType.Events: return dgvEvents;
                default: return dgvFinances;
            }
        }

        // Вызывается при переключении между вкладками
        private void TabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Определяем, какую вкладку выбрали
            switch (tabControl.SelectedIndex)
            {
                case 0:
                    currentRecordType = RecordType.Finances;
                    break;
                case 1:
                    currentRecordType = RecordType.Tasks;
                    break;
                case 2:
                    currentRecordType = RecordType.Events;
                    break;
            }

            // Обновляем всё для новой вкладки
            ConfigureColumnsForCurrentTab(); // Настраиваем колонки
            UpdateDataGridView();             // Заполняем таблицу данными
            LoadCategories();                  // Загружаем категории в фильтр
            UpdateTotals();                     // Обновляем итоги
        }

        // Заполняет текущую таблицу данными из DataManager
        private void UpdateDataGridView()
        {
            DataGridView dgv = GetCurrentDataGridView();
            dgv.Rows.Clear(); // Очищаем старые данные

            // В зависимости от типа записи берем соответствующие данные
            switch (currentRecordType)
            {
                case RecordType.Finances:
                    var finances = DataManager.Finances;
                    // Если выбран не "Все", фильтруем по категории
                    if (currentCategoryFilter != "Все")
                        finances = finances.Where(f => f.Category == currentCategoryFilter).ToList();

                    // Добавляем каждую запись в таблицу
                    foreach (var item in finances)
                    {
                        dgv.Rows.Add(
                            item.Id,
                            item.Title,
                            item.Category,
                            item.Date.ToShortDateString(), // Только дата без времени
                            item.FormattedAmount
                        );
                    }
                    break;

                case RecordType.Tasks:
                    var tasks = DataManager.Tasks;
                    if (currentCategoryFilter != "Все")
                        tasks = tasks.Where(t => t.Category == currentCategoryFilter).ToList();

                    foreach (var item in tasks)
                    {
                        dgv.Rows.Add(
                            item.Id,
                            item.Title,
                            item.Category,
                            item.Date.ToShortDateString(),
                            item.Status,
                            item.DueDate.ToShortDateString()
                        );
                    }
                    break;

                case RecordType.Events:
                    var events = DataManager.Events;
                    if (currentCategoryFilter != "Все")
                        events = events.Where(ev => ev.Category == currentCategoryFilter).ToList();

                    foreach (var item in events)
                    {
                        dgv.Rows.Add(
                            item.Id,
                            item.Title,
                            item.Category,
                            item.Date.ToShortDateString(),
                            item.Location,
                            item.ReminderText
                        );
                    }
                    break;
            }
        }

        // Загружает список категорий в выпадающий список для фильтрации
        private void LoadCategories()
        {
            cmbCategoryFilter.Items.Clear();
            cmbCategoryFilter.Items.Add("Все"); // Сначала добавляем "Все"

            // Получаем уникальные категории из текущего списка записей
            switch (currentRecordType)
            {
                case RecordType.Finances:
                    var finCategories = DataManager.Finances.Select(f => f.Category).Distinct();
                    foreach (var cat in finCategories)
                        cmbCategoryFilter.Items.Add(cat);
                    break;
                case RecordType.Tasks:
                    var taskCategories = DataManager.Tasks.Select(t => t.Category).Distinct();
                    foreach (var cat in taskCategories)
                        cmbCategoryFilter.Items.Add(cat);
                    break;
                case RecordType.Events:
                    var eventCategories = DataManager.Events.Select(e => e.Category).Distinct();
                    foreach (var cat in eventCategories)
                        cmbCategoryFilter.Items.Add(cat);
                    break;
            }

            // Выбираем первый пункт (обычно "Все")
            if (cmbCategoryFilter.Items.Count > 0)
                cmbCategoryFilter.SelectedIndex = 0;
        }

        // Обновляет текст с итогами в нижней панели
        private void UpdateTotals()
        {
            switch (currentRecordType)
            {
                case RecordType.Finances:
                    // Для финансов - общая сумма
                    decimal total = DataManager.Finances.Sum(f => f.Amount);
                    lblTotals.Text = $"Итоговая сумма: {total:N2} ₽";
                    break;
                case RecordType.Tasks:
                    // Для задач - сколько всего и сколько выполнено
                    int totalTasks = DataManager.Tasks.Count;
                    int completed = DataManager.Tasks.Count(t => t.IsCompleted);
                    lblTotals.Text = $"Задачи: всего {totalTasks}, выполнено {completed}";
                    break;
                case RecordType.Events:
                    // Для событий - сколько всего и сколько с напоминанием
                    int totalEvents = DataManager.Events.Count;
                    int withReminder = DataManager.Events.Count(e => e.NeedReminder);
                    lblTotals.Text = $"События: всего {totalEvents}, с напоминанием {withReminder}";
                    break;
            }
        }

        // Вызывается при изменении выбранной категории в фильтре
        private void CmbCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCategoryFilter.SelectedItem != null)
            {
                currentCategoryFilter = cmbCategoryFilter.SelectedItem.ToString();
                UpdateDataGridView(); // Перезаполняем таблицу с новым фильтром
            }
        }

        // Вызывается при нажатии кнопки "Добавить"
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            // В зависимости от текущей вкладки открываем нужную форму
            switch (currentRecordType)
            {
                case RecordType.Finances:
                    var finForm = new FinanceForm();
                    if (finForm.ShowDialog() == DialogResult.OK) // Если пользователь нажал ОК
                    {
                        DataManager.AddFinance(finForm.Record); // Добавляем запись
                        UpdateDataGridView(); // Обновляем таблицу
                        LoadCategories();      // Обновляем фильтр
                        UpdateTotals();         // Обновляем итоги
                    }
                    break;
                case RecordType.Tasks:
                    var taskForm = new TaskForm();
                    if (taskForm.ShowDialog() == DialogResult.OK)
                    {
                        DataManager.AddTask(taskForm.Record);
                        UpdateDataGridView();
                        LoadCategories();
                        UpdateTotals();
                    }
                    break;
                case RecordType.Events:
                    var eventForm = new EventForm();
                    if (eventForm.ShowDialog() == DialogResult.OK)
                    {
                        DataManager.AddEvent(eventForm.Record);
                        UpdateDataGridView();
                        LoadCategories();
                        UpdateTotals();
                    }
                    break;
            }
        }

        // Вызывается при нажатии кнопки "Удалить"
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            DataGridView dgv = GetCurrentDataGridView();

            // Проверяем, выбрана ли какая-нибудь запись
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для удаления");
                return;
            }

            // Спрашиваем подтверждение
            if (MessageBox.Show("Удалить запись?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // Получаем ID выбранной записи (он в первой колонке)
                int id = (int)dgv.SelectedRows[0].Cells[0].Value;

                // Удаляем запись в зависимости от типа
                switch (currentRecordType)
                {
                    case RecordType.Finances:
                        var fin = DataManager.Finances.FirstOrDefault(f => f.Id == id);
                        if (fin != null) DataManager.DeleteFinance(fin);
                        break;
                    case RecordType.Tasks:
                        var task = DataManager.Tasks.FirstOrDefault(t => t.Id == id);
                        if (task != null) DataManager.DeleteTask(task);
                        break;
                    case RecordType.Events:
                        var ev = DataManager.Events.FirstOrDefault(x => x.Id == id);
                        if (ev != null) DataManager.DeleteEvent(ev);
                        break;
                }

                // Обновляем всё после удаления
                UpdateDataGridView();
                LoadCategories();
                UpdateTotals();
            }
        }

        // Вызывается при двойном клике по строке в таблице
        private void Dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Проверяем, что кликнули не на заголовок
            if (e.RowIndex < 0) return;

            DataGridView dgv = (DataGridView)sender;
            int id = (int)dgv.Rows[e.RowIndex].Cells[0].Value; // Получаем ID записи

            // Открываем форму редактирования в зависимости от типа
            switch (currentRecordType)
            {
                case RecordType.Finances:
                    var financeItem = DataManager.Finances.FirstOrDefault(f => f.Id == id);
                    if (financeItem != null)
                    {
                        var editFinanceForm = new FinanceForm(financeItem);
                        if (editFinanceForm.ShowDialog() == DialogResult.OK)
                        {
                            DataManager.SaveAllData(); // Сохраняем изменения
                            UpdateDataGridView();
                            UpdateTotals();
                        }
                    }
                    break;

                case RecordType.Tasks:
                    var taskItem = DataManager.Tasks.FirstOrDefault(t => t.Id == id);
                    if (taskItem != null)
                    {
                        var editTaskForm = new TaskForm(taskItem);
                        if (editTaskForm.ShowDialog() == DialogResult.OK)
                        {
                            DataManager.SaveAllData();
                            UpdateDataGridView();
                            UpdateTotals();
                        }
                    }
                    break;

                case RecordType.Events:
                    var eventItem = DataManager.Events.FirstOrDefault(x => x.Id == id);
                    if (eventItem != null)
                    {
                        var editEventForm = new EventForm(eventItem);
                        if (editEventForm.ShowDialog() == DialogResult.OK)
                        {
                            DataManager.SaveAllData();
                            UpdateDataGridView();
                            UpdateTotals();
                        }
                    }
                    break;
            }
        }

        // Вызывается при нажатии клавиш на клавиатуре
        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            // Если нажали Delete - удаляем запись
            if (e.KeyCode == Keys.Delete)
            {
                BtnDelete_Click(sender, e);
            }
        }

        // Вызывается при нажатии кнопки "Экспорт в CSV"
        private void BtnExport_Click(object sender, EventArgs e)
        {
            // Диалог выбора места сохранения файла
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv|Текстовые файлы (*.txt)|*.txt",
                FileName = $"export_{DateTime.Now:yyyyMMdd_HHmmss}.csv" // Имя с датой и временем
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Записываем данные в файл
                    using (var writer = new System.IO.StreamWriter(saveDialog.FileName))
                    {
                        DataGridView dgv = GetCurrentDataGridView();

                        // Сначала записываем заголовки колонок
                        for (int i = 0; i < dgv.Columns.Count; i++)
                        {
                            writer.Write(dgv.Columns[i].HeaderText);
                            if (i < dgv.Columns.Count - 1)
                                writer.Write(";"); // Разделитель - точка с запятой
                        }
                        writer.WriteLine();

                        // Потом записываем данные из каждой строки
                        foreach (DataGridViewRow row in dgv.Rows)
                        {
                            for (int i = 0; i < dgv.Columns.Count; i++)
                            {
                                writer.Write(row.Cells[i].Value?.ToString() ?? "");
                                if (i < dgv.Columns.Count - 1)
                                    writer.Write(";");
                            }
                            writer.WriteLine();
                        }
                    }
                    MessageBox.Show("Экспорт выполнен успешно!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при экспорте: {ex.Message}");
                }
            }
        }
    }
}