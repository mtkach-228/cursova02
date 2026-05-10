using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace UniversityRegistry.Forms
{
    public partial class Form1 : Form
    {
        private LinkedList<Student> students = new LinkedList<Student>();

        private ListBox listBoxStudents;
        private Button btnAddBachelor, btnAddMaster, btnRemove, btnEdit;
        private Button btnForward, btnBackward, btnFind, btnBachelorsByGroup;
        private Button btnCountBachelors, btnMonthlyCost;
        private Button btnShowBachelors, btnShowMasters;
        private TextBox txtSearch;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Система управління студентами | Світла тема";
            this.Size = new Size(1150, 820);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10);

            // Світла тема для головного вікна (м'який світло-сірий фон)
            this.BackColor = Color.FromArgb(245, 245, 248);
            this.ForeColor = Color.Black;

            // === ГОЛОВНИЙ ЕКРАН (LISTBOX) ===
            listBoxStudents = new ListBox
            {
                Location = new Point(320, 25),
                Size = new Size(780, 725),
                Font = new Font("Consolas", 10),
                BackColor = Color.White,
                ForeColor = Color.Black,
                BorderStyle = BorderStyle.FixedSingle,
                ItemHeight = 18
            };
            this.Controls.Add(listBoxStudents);

            // === ПАНЕЛЬ КЕРУВАННЯ (ЗЛІВА) ===
            int leftPanelX = 20;
            int groupWidth = 270;

            // 1. БЛОК: РЕЄСТРАЦІЯ
            GroupBox grpManage = CreateGroupBox("Керування даними", leftPanelX, 20, groupWidth, 210);
            btnAddBachelor = CreateButton("Додати бакалавра", 15, 30, 240);
            btnAddBachelor.Click += (s, e) => AddStudent<Bachelor>();

            btnAddMaster = CreateButton("Додати магістра", 15, 75, 240);
            btnAddMaster.Click += (s, e) => AddStudent<Master>();

            btnEdit = CreateButton("Редагувати студента", 15, 120, 240);
            btnEdit.Click += (s, e) => EditStudent();

            btnRemove = CreateButton("Відрахувати (видалити)", 15, 165, 240);
            btnRemove.ForeColor = Color.FromArgb(180, 40, 40); // Темно-червоний текст
            btnRemove.FlatAppearance.BorderColor = Color.FromArgb(220, 100, 100); // Червонувата рамка
            btnRemove.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 230, 230); // Рожевий фон при наведенні
            btnRemove.Click += (s, e) => RemoveStudent();

            grpManage.Controls.AddRange(new Control[] { btnAddBachelor, btnAddMaster, btnEdit, btnRemove });

            // 2. БЛОК: ПОШУК ТА ФІЛЬТРИ
            GroupBox grpFilters = CreateGroupBox("Пошук та Фільтрація", leftPanelX, 245, groupWidth, 255);

            txtSearch = new TextBox
            {
                Location = new Point(15, 35),
                Size = new Size(240, 30),
                BackColor = Color.White,
                ForeColor = Color.Black,
                BorderStyle = BorderStyle.FixedSingle
            };

            btnFind = CreateButton("Знайти за прізвищем", 15, 70, 240);
            btnFind.Click += (s, e) => FindBySurname();

            btnShowBachelors = CreateButton("Показати всіх бакалаврів", 15, 115, 240);
            btnShowBachelors.Click += (s, e) => ShowOnlyBachelors();

            btnShowMasters = CreateButton("Показати всіх магістрів", 15, 160, 240);
            btnShowMasters.Click += (s, e) => ShowOnlyMasters();

            btnBachelorsByGroup = CreateButton("Бакалаври за групою", 15, 205, 240);
            btnBachelorsByGroup.Click += (s, e) => ShowBachelorsByGroup();

            grpFilters.Controls.AddRange(new Control[] { txtSearch, btnFind, btnShowBachelors, btnShowMasters, btnBachelorsByGroup });

            // 3. БЛОК: АНАЛІТИКА
            GroupBox grpAnalytics = CreateGroupBox("Фінанси та Статистика", leftPanelX, 515, groupWidth, 120);

            btnCountBachelors = CreateButton("Кількість бакалаврів", 15, 30, 240);
            btnCountBachelors.Click += (s, e) => CountBachelors();

            btnMonthlyCost = CreateButton("Вартість за місяць", 15, 75, 240);
            btnMonthlyCost.Click += (s, e) => CalculateMonthlyCost();

            grpAnalytics.Controls.AddRange(new Control[] { btnCountBachelors, btnMonthlyCost });

            // 4. БЛОК: НАВІГАЦІЯ
            GroupBox grpNav = CreateGroupBox("Навігація по списку", leftPanelX, 650, groupWidth, 100);

            btnBackward = CreateButton("◀", 15, 40, 115);
            btnBackward.Click += (s, e) => ShowBackward();

            btnForward = CreateButton("▶", 140, 40, 115);
            btnForward.Click += (s, e) => ShowForward();

            grpNav.Controls.AddRange(new Control[] { btnBackward, btnForward });
        }

        // Хелпер для створення стилізованих GroupBox
        private GroupBox CreateGroupBox(string title, int x, int y, int width, int height)
        {
            var gb = new GroupBox
            {
                Text = title,
                Location = new Point(x, y),
                Size = new Size(width, height),
                ForeColor = Color.FromArgb(50, 50, 50),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            this.Controls.Add(gb);
            return gb;
        }

        // Хелпер для кнопок (світлий дизайн)
        private Button CreateButton(string text, int x, int y, int width)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 30, 30),
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9)
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 240, 245);

            return btn;
        }

        // ====================== МЕТОДИ ЛОГІКИ ======================

        private void AddStudent<T>() where T : Student, new()
        {
            T student = new T();

            // Загальні дані для всіх
            student.Surname = Prompt("Прізвище");
            if (string.IsNullOrWhiteSpace(student.Surname)) return;

            student.Name = Prompt("Ім'я");
            student.Patronymic = Prompt("По-батькові");

            if (DateTime.TryParse(Prompt("Дата народження (рррр-мм-дд)"), out DateTime bd))
                student.BirthDate = bd;

            student.AdmissionYear = int.TryParse(Prompt("Рік вступу"), out int ay) ? ay : 2024;
            student.GraduationYear = int.TryParse(Prompt("Рік закінчення"), out int gy) ? gy : 2028;
            student.Group = Prompt("Група");
            student.Course = int.TryParse(Prompt("Курс"), out int c) ? c : 1;
            student.CostPerYear = decimal.TryParse(Prompt("Вартість за рік"), out decimal cost) ? cost : 0;

            // Специфічні дані тільки для магістрів
            if (student is Master m)
            {
                string durationStr = Prompt("Тривалість навчання (наприклад, 1,5)");
                if (double.TryParse(durationStr.Replace(',', '.'), out double duration))
                    m.StudyDuration = duration;
                else
                    m.StudyDuration = 1.5; // Значення за замовчуванням

                string cert = Prompt("Державна атестація (за замовчуванням: Захист дипломної роботи)");
                m.StateCertification = string.IsNullOrWhiteSpace(cert) ? "Захист дипломної роботи" : cert;
            }

            students.AddLast(student);
            MessageBox.Show($"{typeof(T).Name} успішно доданий!", "Успіх");
            ShowForward();
        }

        private string Prompt(string text) => Microsoft.VisualBasic.Interaction.InputBox(text + ":", "Введення", "");

        private void ShowForward()
        {
            listBoxStudents.Items.Clear();
            foreach (var s in students) listBoxStudents.Items.Add(s);
        }

        private void ShowBackward()
        {
            listBoxStudents.Items.Clear();
            var current = students.Last;
            while (current != null)
            {
                listBoxStudents.Items.Add(current.Value);
                current = current.Previous;
            }
        }

        private void RemoveStudent()
        {
            if (listBoxStudents.SelectedItem is Student selected)
            {
                students.Remove(selected);
                MessageBox.Show("Студент відрахований.");
                ShowForward();
            }
            else MessageBox.Show("Оберіть студента у списку (клікніть по ньому).", "Увага");
        }

        private void EditStudent()
        {
            string surnameToEdit = Prompt("Введіть прізвище студента для редагування");
            if (string.IsNullOrWhiteSpace(surnameToEdit)) return;

            var student = students.FirstOrDefault(s => s.Surname.IndexOf(surnameToEdit, StringComparison.OrdinalIgnoreCase) >= 0);

            if (student != null)
            {
                string newGroup = Prompt($"Введіть нову групу (поточна: {student.Group})");
                if (!string.IsNullOrWhiteSpace(newGroup)) student.Group = newGroup;

                string newCourseStr = Prompt($"Введіть новий курс (поточний: {student.Course})");
                if (int.TryParse(newCourseStr, out int newCourse)) student.Course = newCourse;

                string newCostStr = Prompt($"Введіть нову вартість за рік (поточна: {student.CostPerYear})");
                if (decimal.TryParse(newCostStr, out decimal newCost)) student.CostPerYear = newCost;

                // Редагування специфічних полів для магістра
                if (student is Master m)
                {
                    string newDuration = Prompt($"Змінити тривалість навчання (поточна: {m.StudyDuration})");
                    if (double.TryParse(newDuration.Replace(',', '.'), out double d)) m.StudyDuration = d;

                    string newCert = Prompt($"Змінити вид атестації (поточна: {m.StateCertification})");
                    if (!string.IsNullOrWhiteSpace(newCert)) m.StateCertification = newCert;
                }

                MessageBox.Show("Дані успішно оновлено!", "Успіх");
                ShowForward();
            }
            else MessageBox.Show("Студента з таким прізвищем не знайдено.", "Помилка");
        }

        private void FindBySurname()
        {
            string surname = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(surname))
            {
                MessageBox.Show("Введіть прізвище у поле пошуку.");
                return;
            }

            var found = students.Where(s => s.Surname.IndexOf(surname, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            listBoxStudents.Items.Clear();
            found.ForEach(f => listBoxStudents.Items.Add(f));

            if (found.Count == 0) MessageBox.Show("Студента не знайдено.");
        }

        private void ShowBachelorsByGroup()
        {
            string group = Prompt("Введіть групу");
            if (string.IsNullOrWhiteSpace(group)) return;

            var result = students.OfType<Bachelor>()
                .Where(b => b.Group.Equals(group, StringComparison.OrdinalIgnoreCase))
                .ToList();

            listBoxStudents.Items.Clear();
            result.ForEach(r => listBoxStudents.Items.Add(r));

            if (result.Count == 0) MessageBox.Show("Бакалаврів у цій групі немає.");
        }

        private void CountBachelors()
        {
            int count = students.OfType<Bachelor>().Count();
            MessageBox.Show($"Загальна кількість бакалаврів: {count}", "Кількість");
        }

        private void CalculateMonthlyCost()
        {
            string surname = Prompt("Введіть прізвище");
            if (string.IsNullOrWhiteSpace(surname)) return;

            var student = students.FirstOrDefault(s => s.Surname.IndexOf(surname, StringComparison.OrdinalIgnoreCase) >= 0);

            if (student != null) MessageBox.Show($"Вартість за місяць: {student.GetMonthlyCost():F2} грн", "Розрахунок");
            else MessageBox.Show("Студента не знайдено.");
        }

        private void ShowOnlyBachelors()
        {
            var bachelors = students.OfType<Bachelor>().ToList();
            listBoxStudents.Items.Clear();
            bachelors.ForEach(b => listBoxStudents.Items.Add(b));
            if (bachelors.Count == 0) MessageBox.Show("У списку немає жодного бакалавра.", "Інформація");
        }

        private void ShowOnlyMasters()
        {
            var masters = students.OfType<Master>().ToList();
            listBoxStudents.Items.Clear();
            masters.ForEach(m => listBoxStudents.Items.Add(m));
            if (masters.Count == 0) MessageBox.Show("У списку немає жодного магістра.", "Інформація");
        }
    }
}