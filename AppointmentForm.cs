using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Drawing;
using System.Windows.Forms;

namespace VetLapaApp
{
    public partial class AppointmentForm : Form
    {
        private ComboBox cmbClients;
        private ComboBox cmbDoctors;
        private ComboBox cmbServices;
        private DateTimePicker dtpDate;
        private DateTimePicker dtpTime;
        private Button btnSave;

        public AppointmentForm()
        {
            this.Text = "Новая запись на приём";
            this.Size = new Size(400, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int labelX = 30;
            int inputX = 30;
            int inputWidth = 320;
            int startY = 30;
            int stepY = 60;

            // Клиент
            this.Controls.Add(new Label() { Text = "Клиент:", Location = new Point(labelX, startY), Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            cmbClients = new ComboBox() { Location = new Point(inputX, startY + 25), Width = inputWidth, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(cmbClients);

            // Врач
            this.Controls.Add(new Label() { Text = "Врач:", Location = new Point(labelX, startY + stepY), Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            cmbDoctors = new ComboBox() { Location = new Point(inputX, startY + stepY + 25), Width = inputWidth, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(cmbDoctors);

            // Услуга
            this.Controls.Add(new Label() { Text = "Услуга:", Location = new Point(labelX, startY + stepY * 2), Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            cmbServices = new ComboBox() { Location = new Point(inputX, startY + stepY * 2 + 25), Width = inputWidth, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(cmbServices);

            // Дата
            this.Controls.Add(new Label() { Text = "Дата:", Location = new Point(labelX, startY + stepY * 3), Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            dtpDate = new DateTimePicker() { Location = new Point(inputX, startY + stepY * 3 + 25), Width = 150, Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(dtpDate);

            // Время
            this.Controls.Add(new Label() { Text = "Время:", Location = new Point(inputX + 170, startY + stepY * 3), Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            dtpTime = new DateTimePicker() { Location = new Point(inputX + 170, startY + stepY * 3 + 25), Width = 150, Format = DateTimePickerFormat.Time, ShowUpDown = true, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(dtpTime);

            // Кнопка Сохранить
            btnSave = new Button() { Text = "Сохранить", Location = new Point(inputX, startY + stepY * 4 + 10), Width = inputWidth, Height = 40, BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold), Cursor = Cursors.Hand };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            LoadComboBoxes();
        }

        private void LoadComboBoxes()
        {
            string connString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();

                // Загружаем клиентов
                SqlDataAdapter daClients = new SqlDataAdapter("SELECT Ид_Пользователя, ФИО FROM Пользователи WHERE Роль = 'Клиент'", con);
                DataTable dtClients = new DataTable();
                daClients.Fill(dtClients);
                cmbClients.DataSource = dtClients;
                cmbClients.DisplayMember = "ФИО";
                cmbClients.ValueMember = "Ид_Пользователя";

                // Загружаем врачей
                SqlDataAdapter daDoctors = new SqlDataAdapter("SELECT Ид_Пользователя, ФИО FROM Пользователи WHERE Роль = 'Врач'", con);
                DataTable dtDoctors = new DataTable();
                daDoctors.Fill(dtDoctors);
                cmbDoctors.DataSource = dtDoctors;
                cmbDoctors.DisplayMember = "ФИО";
                cmbDoctors.ValueMember = "Ид_Пользователя";

                // Загружаем услуги
                SqlDataAdapter daServices = new SqlDataAdapter("SELECT Ид_Услуги, Название FROM Услуги", con);
                DataTable dtServices = new DataTable();
                daServices.Fill(dtServices);
                cmbServices.DataSource = dtServices;
                cmbServices.DisplayMember = "Название";
                cmbServices.ValueMember = "Ид_Услуги";
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cmbClients.SelectedIndex == -1 || cmbDoctors.SelectedIndex == -1 || cmbServices.SelectedIndex == -1)
            {
                MessageBox.Show("Пожалуйста, выберите клиента, врача и услугу.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Берем выбранные ID
            int clientId = (int)cmbClients.SelectedValue;
            int doctorId = (int)cmbDoctors.SelectedValue;
            int serviceId = (int)cmbServices.SelectedValue;
            DateTime date = dtpDate.Value.Date;
            TimeSpan time = dtpTime.Value.TimeOfDay;

            string connString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    con.Open();

                    // 1. ПРОВЕРКА: не занято ли это время у врача
                    string checkQuery = "SELECT COUNT(*) FROM Записи WHERE Ид_Врача = @docId AND Дата_Приема = @date AND Время_Приема = @time AND Ид_Статуса != 3"; // 3 - это "Отменён"
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@docId", doctorId);
                        checkCmd.Parameters.AddWithValue("@date", date);
                        checkCmd.Parameters.AddWithValue("@time", time);

                        int count = (int)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            MessageBox.Show("У этого врача уже есть запись на выбранное время!\nВыберите другое время.", "Время занято", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // 2. СОХРАНЕНИЕ: если время свободно, создаем запись
                    string insertQuery = @"INSERT INTO Записи (Ид_Клиента, Ид_Врача, Ид_Услуги, Дата_Приема, Время_Приема, Ид_Статуса) 
                                           VALUES (@clientId, @docId, @serviceId, @date, @time, 1)"; // 1 - это "Записан"
                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, con))
                    {
                        insertCmd.Parameters.AddWithValue("@clientId", clientId);
                        insertCmd.Parameters.AddWithValue("@docId", doctorId);
                        insertCmd.Parameters.AddWithValue("@serviceId", serviceId);
                        insertCmd.Parameters.AddWithValue("@date", date);
                        insertCmd.Parameters.AddWithValue("@time", time);

                        insertCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Запись успешно создана!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); // Закрываем форму
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при создании записи: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}