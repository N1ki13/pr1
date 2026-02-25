using System;
using System.Drawing;
using System.Windows.Forms;
using ReportMaster.Models;

namespace ReportMaster
{
    public partial class EventForm : Form
    {
        // Здесь будет храниться событие, которое добавляем или редактируем
        public EventRecord Record { get; private set; }

        // Элементы на форме
        private TextBox txtTitle;           // Поле для названия события
        private ComboBox cmbCategory;        // Список категорий
        private DateTimePicker dtpDate;      // Календарь для выбора даты
        private TextBox txtLocation;         // Поле для места проведения
        private CheckBox chkReminder;        // Отметка "Нужно напоминание"
        private Button btnOk;                 // Кнопка ОК
        private Button btnCancel;              // Кнопка Отмена

        // Конструктор для создания нового события
        public EventForm()
        {
            InitializeComponent();           // Создаем все элементы на форме
            Record = new EventRecord();       // Создаем новое пустое событие
            this.Text = "Добавление события"; // Заголовок окна
        }

        // Конструктор для редактирования существующего события
        public EventForm(EventRecord record)
        {
            InitializeComponent();           // Создаем все элементы на форме
            Record = record;                   // Получаем событие для редактирования
            this.Text = "Редактирование события"; // Заголовок окна
            LoadRecordToForm();                // Заполняем поля данными из события
        }

        // Создание и настройка всех элементов на форме
        private void InitializeComponent()
        {
            // Настройка окна
            this.Size = new Size(400, 280);
            this.StartPosition = FormStartPosition.CenterParent; // По центру родительского окна
            this.FormBorderStyle = FormBorderStyle.FixedDialog;  // Нельзя изменять размер

            // Название события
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
                DropDownStyle = ComboBoxStyle.DropDownList // Только выбор из списка
            };
            cmbCategory.Items.AddRange(new string[] { "Праздник", "Работа", "Встреча", "Другое" });
            cmbCategory.SelectedIndex = 0; // По умолчанию выбираем первый пункт

            // Дата события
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

            // Место проведения
            var lblLocation = new Label
            {
                Text = "Место:",
                Location = new Point(20, 125),
                Size = new Size(80, 25)
            };

            txtLocation = new TextBox
            {
                Location = new Point(110, 125),
                Size = new Size(250, 25),
                Text = "Не указано" // Значение по умолчанию
            };

            // Напоминание
            var lblReminder = new Label
            {
                Text = "Напомнить:",
                Location = new Point(20, 160),
                Size = new Size(80, 25)
            };

            chkReminder = new CheckBox
            {
                Text = "Нужно напоминание",
                Location = new Point(110, 160),
                Size = new Size(150, 25)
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
                lblLocation, txtLocation,
                lblReminder, chkReminder,
                btnOk, btnCancel
            });
        }

        // Заполняет поля формы данными из события (при редактировании)
        private void LoadRecordToForm()
        {
            txtTitle.Text = Record.Title;               // Название
            cmbCategory.SelectedItem = Record.Category;  // Категория
            dtpDate.Value = Record.Date;                 // Дата
            txtLocation.Text = Record.Location;          // Место
            chkReminder.Checked = Record.NeedReminder;   // Нужно ли напоминание
        }

        // Проверяет введенные данные и сохраняет их в событие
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

            // Сохраняем все данные в событие
            Record.Title = title;
            Record.Category = category;
            Record.Date = dtpDate.Value;
            Record.Location = txtLocation.Text;
            Record.NeedReminder = chkReminder.Checked;
        }
    }
}