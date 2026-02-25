using System;
using System.Drawing;
using System.Windows.Forms;
using ReportMaster.Models;

namespace ReportMaster
{
    public partial class TaskForm : Form
    {
        // Здесь будет храниться задача, которую добавляем или редактируем
        public TaskRecord Record { get; private set; }

        // Элементы на форме
        private TextBox txtTitle;           // Поле для названия задачи
        private ComboBox cmbCategory;        // Список категорий
        private DateTimePicker dtpDate;      // Дата создания
        private DateTimePicker dtpDueDate;   // Срок выполнения
        private CheckBox chkCompleted;       // Отметка "Выполнено"
        private Button btnOk;                 // Кнопка ОК
        private Button btnCancel;              // Кнопка Отмена

        // Конструктор для создания новой задачи
        public TaskForm()
        {
            InitializeComponent();           // Создаем все элементы на форме
            Record = new TaskRecord();        // Создаем новую пустую задачу
            this.Text = "Добавление задачи";  // Заголовок окна
        }

        // Конструктор для редактирования существующей задачи
        public TaskForm(TaskRecord record)
        {
            InitializeComponent();           // Создаем все элементы на форме
            Record = record;                   // Получаем задачу для редактирования
            this.Text = "Редактирование задачи"; // Заголовок окна
            LoadRecordToForm();                // Заполняем поля данными из задачи
        }

        // Создание и настройка всех элементов на форме
        private void InitializeComponent()
        {
            // Настройка окна
            this.Size = new Size(400, 280);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            // Название задачи
            var lblTitle = new Label
            {
                Text = "Название:",
                Location = new Point(20, 20),
                Size = new Size(80, 25)
            };

            txtTitle = new TextBox
            {
                Location = new Point(110, 20),
                Size = new Size(250, 25)
            };

            // Категория
            var lblCategory = new Label
            {
                Text = "Категория:",
                Location = new Point(20, 55),
                Size = new Size(80, 25)
            };

            cmbCategory = new ComboBox
            {
                Location = new Point(110, 55),
                Size = new Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCategory.Items.AddRange(new string[] { "Работа", "Дом", "Учеба", "Личное" });
            cmbCategory.SelectedIndex = 0; // По умолчанию выбираем первый пункт

            // Дата создания
            var lblDate = new Label
            {
                Text = "Дата:",
                Location = new Point(20, 90),
                Size = new Size(80, 25)
            };

            dtpDate = new DateTimePicker
            {
                Location = new Point(110, 90),
                Size = new Size(250, 25),
                Value = DateTime.Now // По умолчанию сегодня
            };

            // Срок выполнения
            var lblDueDate = new Label
            {
                Text = "Срок:",
                Location = new Point(20, 125),
                Size = new Size(80, 25)
            };

            dtpDueDate = new DateTimePicker
            {
                Location = new Point(110, 125),
                Size = new Size(250, 25),
                Value = DateTime.Now.AddDays(1) // По умолчанию завтра
            };

            // Статус
            var lblStatus = new Label
            {
                Text = "Статус:",
                Location = new Point(20, 160),
                Size = new Size(80, 25)
            };

            chkCompleted = new CheckBox
            {
                Text = "Выполнено",
                Location = new Point(110, 160),
                Size = new Size(100, 25)
            };

            // Кнопка ОК
            btnOk = new Button
            {
                Text = "OK",
                Location = new Point(180, 200),
                Size = new Size(80, 30),
                DialogResult = DialogResult.OK
            };
            btnOk.Click += BtnOk_Click; // При нажатии проверяем данные

            // Кнопка Отмена
            btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(280, 200),
                Size = new Size(80, 30),
                DialogResult = DialogResult.Cancel
            };

            // Добавляем все элементы на форму
            this.Controls.AddRange(new Control[]
            {
                lblTitle, txtTitle,
                lblCategory, cmbCategory,
                lblDate, dtpDate,
                lblDueDate, dtpDueDate,
                lblStatus, chkCompleted,
                btnOk, btnCancel
            });
        }

        // Заполняет поля формы данными из задачи (при редактировании)
        private void LoadRecordToForm()
        {
            txtTitle.Text = Record.Title;               // Название
            cmbCategory.SelectedItem = Record.Category;  // Категория
            dtpDate.Value = Record.Date;                 // Дата создания
            dtpDueDate.Value = Record.DueDate;           // Срок
            chkCompleted.Checked = Record.IsCompleted;   // Выполнено или нет
        }

        // Проверяет введенные данные и сохраняет их в задачу
        private void BtnOk_Click(object sender, EventArgs e)
        {
            // Проверяем что название не пустое
            string title = txtTitle.Text.Trim();
            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Введите название");
                this.DialogResult = DialogResult.None; // Не закрываем форму
                return;
            }

            // Проверяем что категория выбрана
            string category = cmbCategory.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(category))
            {
                MessageBox.Show("Выберите категорию");
                this.DialogResult = DialogResult.None; // Не закрываем форму
                return;
            }

            // Сохраняем все данные в задачу
            Record.Title = title;
            Record.Category = category;
            Record.Date = dtpDate.Value;
            Record.DueDate = dtpDueDate.Value;
            Record.IsCompleted = chkCompleted.Checked;
        }
    }
}