using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Drawing;
using System.Windows.Forms;

namespace VetLapaApp
{
    public partial class MainForm : Form
    {
        private string userRole;
        private string userName;
        private DataGridView dgvAppointments;
        private ComboBox cmbFilter;
        private Label lblWelcome;

        public MainForm(string role, string name)
        {
            userRole = role;
            userName = name;

            this.Text = $"ВетЦентр «Лапа» - {role}: {name}";
            this.Size = new Size(950, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            // Приветствие
            lblWelcome = new Label()
            {
                Text = $"Добро пожаловать, {name}!",
                Location = new Point(30, 30),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.Teal,
                AutoSize = true
            };
            this.Controls.Add(lblWelcome);

            // --- БЛОК ФИЛЬТРА ---
            Label lblFilter = new Label()
            {
                Text = "Фильтр:",
                Location = new Point(30, 90),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoSize = true
            };

            cmbFilter = new ComboBox()
            {
                Location = new Point(110, 88),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 11)
            };

            if (userRole == "Администратор")
            {
                cmbFilter.Items.Add("Все записи");
                cmbFilter.Items.Add("Только свободные окна");
            }
            else if (userRole == "Врач")
            {
                cmbFilter.Items.Add("Мои записи на сегодня");
            }
            else
            {
                cmbFilter.Items.Add("Мои записи");
            }
            cmbFilter.SelectedIndex = 0;
            cmbFilter.SelectedIndexChanged += (s, e) => LoadData();

            this.Controls.Add(lblFilter);
            this.Controls.Add(cmbFilter);

            // Кнопка обновить
            Button btnRefresh = new Button()
            {
                Text = "Обновить",
                Location = new Point(350, 85),
                Width = 120,
                Height = 32,
                BackColor = Color.Teal,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadData();
            this.Controls.Add(btnRefresh);

            // Кнопки для Администратора
            if (userRole == "Администратор")
            {
                Button btnAdd = new Button()
                {
                    Text = "+ Новая запись",
                    Location = new Point(490, 85),
                    Width = 150,
                    Height = 32,
                    BackColor = Color.SeaGreen,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnAdd.FlatAppearance.BorderSize = 0;
                btnAdd.Click += (s, e) => {
                    AppointmentForm appForm = new AppointmentForm();
                    appForm.ShowDialog();
                    LoadData(); // Обновляем таблицу после закрытия формы
                };
                this.Controls.Add(btnAdd);

                Button btnCancel = new Button()
                {
                    Text = "Отменить запись",
                    Location = new Point(660, 85),
                    Width = 150,
                    Height = 32,
                    BackColor = Color.IndianRed,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnCancel.FlatAppearance.BorderSize = 0;
                btnCancel.Click += (s, e) => ChangeStatus(3, "отменить"); // 3 - Отменён
                this.Controls.Add(btnCancel);
            }
            // Кнопка Расписание (добавь после кнопки "Отменить запись")
            Button btnSchedule = new Button()
            {
                Text = "Расписание",
                Location = new Point(830, 85), // Сдвигаем вправо
                Width = 75,
                Height = 32,
                BackColor = Color.SlateGray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSchedule.FlatAppearance.BorderSize = 0;
            btnSchedule.Click += (s, e) => {
                ScheduleForm schForm = new ScheduleForm();
                schForm.ShowDialog();
            };
            this.Controls.Add(btnSchedule);
            // Таблица для вывода
            dgvAppointments = new DataGridView()
            {
                Location = new Point(30, 140),
                Size = new Size(875, 450),
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 10),
                ColumnHeadersHeight = 35,
                AllowUserToResizeRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvAppointments.ColumnHeadersDefaultCellStyle.BackColor = Color.Teal;
            dgvAppointments.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvAppointments.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvAppointments.EnableHeadersVisualStyles = false;
            dgvAppointments.AlternatingRowsDefaultCellStyle.BackColor = Color.LightCyan;

            this.Controls.Add(dgvAppointments);

            // Кнопка для Врача
            if (userRole == "Врач")
            {
                Button btnComplete = new Button()
                {
                    Text = "Отметить как «Проведён»",
                    Location = new Point(30, 605),
                    Width = 220,
                    Height = 35,
                    BackColor = Color.SteelBlue,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnComplete.FlatAppearance.BorderSize = 0;
                btnComplete.Click += (s, e) => ChangeStatus(2, "провести"); // 2 - Проведён
                this.Controls.Add(btnComplete);
            }

            LoadData();
        }

        // Универсальный метод для смены статуса (отмена или проведение)
        private void ChangeStatus(int newStatusId, string actionText)
        {
            if (dgvAppointments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Сначала выберите запись в таблице!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Вы уверены, что хотите {actionText} выбранную запись?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Берем данные из выделенной строки
                string selectedClient = dgvAppointments.SelectedRows[0].Cells["Клиент"].Value.ToString();
                string selectedDate = dgvAppointments.SelectedRows[0].Cells["Дата"].Value.ToString();
                string selectedTime = dgvAppointments.SelectedRows[0].Cells["Время"].Value.ToString();

                string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    try
                    {
                        con.Open();
                        // Меняем статус. Ищем запись по клиенту, дате и времени
                        string updateQ = @"UPDATE Записи 
                                           SET Ид_Статуса = @status 
                                           WHERE Ид_Клиента = (SELECT Ид_Пользователя FROM Пользователи WHERE ФИО = @client)
                                           AND Дата_Приема = @date AND Время_Приема = @time";

                        using (SqlCommand cmd = new SqlCommand(updateQ, con))
                        {
                            cmd.Parameters.AddWithValue("@status", newStatusId);
                            cmd.Parameters.AddWithValue("@client", selectedClient);
                            cmd.Parameters.AddWithValue("@date", selectedDate);
                            cmd.Parameters.AddWithValue("@time", selectedTime);
                            cmd.ExecuteNonQuery();
                        }
                        MessageBox.Show($"Статус записи успешно изменён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData(); // Обновляем таблицу
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при изменении статуса: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void LoadData()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            string query = "";

            // Формируем запрос в зависимости от роли. 
            // CONVERT(varchar(5), ..., 108) превращает время в красивую строку ЧЧ:ММ
            if (userRole == "Администратор")
            {
                query = @"SELECT 
                            з.Дата_Приема AS [Дата], 
                            CONVERT(varchar(5), з.Время_Приема, 108) AS [Время], 
                            п_врач.ФИО AS [Врач], 
                            п_кл.ФИО AS [Клиент], 
                            у.Название AS [Услуга], 
                            с.Название AS [Статус]
                          FROM Записи з
                          JOIN Пользователи п_врач ON з.Ид_Врача = п_врач.Ид_Пользователя
                          JOIN Пользователи п_кл ON з.Ид_Клиента = п_кл.Ид_Пользователя
                          JOIN Услуги у ON з.Ид_Услуги = у.Ид_Услуги
                          JOIN Статусы с ON з.Ид_Статуса = с.Ид_Статуса
                          ORDER BY з.Дата_Приема, з.Время_Приема";
            }
            else if (userRole == "Врач")
            {
                query = @"SELECT 
                            з.Дата_Приема AS [Дата], 
                            CONVERT(varchar(5), з.Время_Приема, 108) AS [Время], 
                            п_кл.ФИО AS [Клиент], 
                            у.Название AS [Услуга], 
                            с.Название AS [Статус]
                          FROM Записи з
                          JOIN Пользователи п_кл ON з.Ид_Клиента = п_кл.Ид_Пользователя
                          JOIN Пользователи п_врач ON з.Ид_Врача = п_врач.Ид_Пользователя
                          JOIN Услуги у ON з.Ид_Услуги = у.Ид_Услуги
                          JOIN Статусы с ON з.Ид_Статуса = с.Ид_Статуса
                          WHERE п_врач.ФИО = @UserName
                          ORDER BY з.Дата_Приема, з.Время_Приема";
            }
            else // Клиент
            {
                query = @"SELECT 
                            з.Дата_Приема AS [Дата], 
                            CONVERT(varchar(5), з.Время_Приема, 108) AS [Время], 
                            п_врач.ФИО AS [Врач], 
                            у.Название AS [Услуга], 
                            с.Название AS [Статус]
                          FROM Записи з
                          JOIN Пользователи п_врач ON з.Ид_Врача = п_врач.Ид_Пользователя
                          JOIN Пользователи п_кл ON з.Ид_Клиента = п_кл.Ид_Пользователя
                          JOIN Услуги у ON з.Ид_Услуги = у.Ид_Услуги
                          JOIN Статусы с ON з.Ид_Статуса = с.Ид_Статуса
                          WHERE п_кл.ФИО = @UserName
                          ORDER BY з.Дата_Приема, з.Время_Приема";
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserName", userName);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        System.Data.DataTable dt = new System.Data.DataTable();
                        da.Fill(dt);

                        dgvAppointments.DataSource = dt;

                        // Форматируем только дату, так как время мы уже превратили в строку в SQL запросе
                        if (dgvAppointments.Columns.Contains("Дата"))
                        {
                            dgvAppointments.Columns["Дата"].DefaultCellStyle.Format = "dd.MM.yyyy";
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}