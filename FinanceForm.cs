using System;
using System.Drawing;
using System.Windows.Forms;
using ReportMaster.Models;

namespace ReportMaster
{
    public partial class FinanceForm : Form
    {
        // Здесь будет храниться финансовая запись, которую добавляем или редактируем
        public FinanceRecord Record { get; private set; }

        // Элементы на форме
        private TextBox txtTitle;           // Поле для названия
        private ComboBox cmbCategory;        // Список категорий (Доход/Расход)
        private DateTimePicker dtpDate;      // Календарь для выбора даты
        private TextBox txtAmount;           // Поле для суммы
        private Button btnOk;                 // Кнопка ОК
        private Button btnCancel;              // Кнопка Отмена

        // Конструктор для создания новой записи
        public FinanceForm()
        {
            InitializeComponent();           // Создаем все элементы на форме
            Record = new FinanceRecord();     // Создаем новую пустую запись
            this.Text = "Добавление финансовой записи"; // Заголовок окна
        }

        // Конструктор для редактирования существующей записи
        public FinanceForm(FinanceRecord record)
        {
            InitializeComponent();           // Создаем все элементы на форме
            Record = record;                   // Получаем запись для редактирования
            this.Text = "Редактирование финансовой записи"; // Заголовок окна
            LoadRecordToForm();                // Заполняем поля данными из записи
        }

        // Создание и настройка всех элементов на форме
        private void InitializeComponent()
        {
            // Настройка окна
            this.Size = new Size(400, 250);
            this.StartPosition = FormStartPosition.CenterParent; // По центру родительского окна
            this.FormBorderStyle = FormBorderStyle.FixedDialog;  // Нельзя изменять размер
            this.MaximizeBox = false; // Убираем кнопку разворачивания
            this.MinimizeBox = false; // Убираем кнопку сворачивания

            // Название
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
            cmbCategory.Items.AddRange(new string[] { "Доход", "Расход" });
            cmbCategory.SelectedIndex = 0; // По умолчанию выбираем "Доход"

            // Дата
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

            // Сумма
            var lblAmount = new Label
            {
                Text = "Сумма:",
                Location = new Point(20, 125),
                Size = new Size(80, 25)
            };

            txtAmount = new TextBox
            {
                Location = new Point(110, 125),
                Size = new Size(250, 25)
            };

            // Кнопка ОК
            btnOk = new Button
            {
                Text = "OK",
                Location = new Point(180, 170),
                Size = new Size(80, 30),
                DialogResult = DialogResult.OK
            };
            btnOk.Click += BtnOk_Click; // При нажатии проверяем данные

            // Кнопка Отмена
            btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(280, 170),
                Size = new Size(80, 30),
                DialogResult = DialogResult.Cancel
            };

            // Добавляем все элементы на форму
            this.Controls.AddRange(new Control[]
            {
                lblTitle, txtTitle,
                lblCategory, cmbCategory,
                lblDate, dtpDate,
                lblAmount, txtAmount,
                btnOk, btnCancel
            });
        }

        // Заполняет поля формы данными из записи (при редактировании)
        private void LoadRecordToForm()
        {
            txtTitle.Text = Record.Title;                    // Название
            cmbCategory.SelectedItem = Record.Category;       // Категория
            dtpDate.Value = Record.Date;                      // Дата
            txtAmount.Text = Math.Abs(Record.Amount).ToString(); // Сумма (без знака минус)
        }

        // Проверяет введенные данные и сохраняет их в запись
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

            // Проверяем что сумма введена правильно (число)
            if (!decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                MessageBox.Show("Введите корректную сумму");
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

            // Сохраняем данные в запись
            Record.Title = title;
            Record.Category = category;
            Record.Date = dtpDate.Value;

            // Если это расход и сумма положительная - делаем её отрицательной
            if (category == "Расход" && amount > 0)
                amount = -amount;

            Record.Amount = amount;
        }
    }
}