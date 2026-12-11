using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Drawing;
using System.Windows.Forms;

namespace VetLapaApp
{
    public partial class ScheduleForm : Form
    {
        private DataGridView dgvSchedules;
        private ComboBox cmbDoctors;
        private DateTimePicker dtpDate;
        private DateTimePicker dtpStart;
        private DateTimePicker dtpEnd;
        private Button btnAdd;

        public ScheduleForm()
        {
            this.Text = "Управление расписанием врачей";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.WhiteSmoke;

            // Блок добавления
            Label lblDoc = new Label() { Text = "Врач:", Location = new Point(20, 20), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            cmbDoctors = new ComboBox() { Location = new Point(20, 45), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };

            Label lblDate = new Label() { Text = "Дата:", Location = new Point(210, 20), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            dtpDate = new DateTimePicker() { Location = new Point(210, 45), Width = 120, Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 10) };

            Label lblStart = new Label() { Text = "Начало:", Location = new Point(340, 20), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            dtpStart = new DateTimePicker() { Location = new Point(340, 45), Width = 80, Format = DateTimePickerFormat.Time, ShowUpDown = true, Font = new Font("Segoe UI", 10) };

            Label lblEnd = new Label() { Text = "Конец:", Location = new Point(430, 20), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            dtpEnd = new DateTimePicker() { Location = new Point(430, 45), Width = 80, Format = DateTimePickerFormat.Time, ShowUpDown = true, Font = new Font("Segoe UI", 10) };

            btnAdd = new Button() { Text = "Добавить смену", Location = new Point(530, 43), Width = 130, Height = 28, BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;

            this.Controls.Add(lblDoc); this.Controls.Add(cmbDoctors);
            this.Controls.Add(lblDate); this.Controls.Add(dtpDate);
            this.Controls.Add(lblStart); this.Controls.Add(dtpStart);
            this.Controls.Add(lblEnd); this.Controls.Add(dtpEnd);
            this.Controls.Add(btnAdd);

            // Таблица
            dgvSchedules = new DataGridView()
            {
                Location = new Point(20, 100),
                Size = new Size(640, 340),
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 10),
                ColumnHeadersHeight = 35,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvSchedules.ColumnHeadersDefaultCellStyle.BackColor = Color.Teal;
            dgvSchedules.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSchedules.EnableHeadersVisualStyles = false;
            this.Controls.Add(dgvSchedules);

            LoadDoctors();
            LoadSchedules();
        }

        private void LoadDoctors()
        {
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT Ид_Пользователя, ФИО FROM Пользователи WHERE Роль = 'Врач'", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbDoctors.DataSource = dt;
                cmbDoctors.DisplayMember = "ФИО";
                cmbDoctors.ValueMember = "Ид_Пользователя";
            }
        }

        private void LoadSchedules()
        {
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                string q = @"SELECT 
                                р.Ид_Расписания, 
                                п.ФИО AS [Врач], 
                                р.Дата_Работы AS [Дата], 
                                CONVERT(varchar(5), р.Время_Начала, 108) AS [Начало],
                                CONVERT(varchar(5), р.Время_Конца, 108) AS [Конец]
                             FROM Расписание р
                             JOIN Пользователи п ON р.Ид_Врача = п.Ид_Пользователя
                             ORDER BY р.Дата_Работы, р.Время_Начала";
                SqlDataAdapter da = new SqlDataAdapter(q, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSchedules.DataSource = dt;
                dgvSchedules.Columns["Ид_Расписания"].Visible = false;
                dgvSchedules.Columns["Дата"].DefaultCellStyle.Format = "dd.MM.yyyy";
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            int docId = (int)cmbDoctors.SelectedValue;
            DateTime date = dtpDate.Value.Date;
            TimeSpan start = dtpStart.Value.TimeOfDay;
            TimeSpan end = dtpEnd.Value.TimeOfDay;

            if (start >= end)
            {
                MessageBox.Show("Время начала должно быть меньше времени конца!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                string q = "INSERT INTO Расписание (Ид_Врача, Дата_Работы, Время_Начала, Время_Конца) VALUES (@doc, @date, @start, @end)";
                using (SqlCommand cmd = new SqlCommand(q, con))
                {
                    cmd.Parameters.AddWithValue("@doc", docId);
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.Parameters.AddWithValue("@start", start);
                    cmd.Parameters.AddWithValue("@end", end);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadSchedules();
            MessageBox.Show("Смена успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}