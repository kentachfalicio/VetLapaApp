using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Drawing;
using System.Windows.Forms;

namespace VetLapaApp
{
    public partial class LoginForm : Form
    {
        private TextBox txtLogin;
        private TextBox txtPassword;
        private Button btnLogin;

        public LoginForm()
        {
            // Настройка основного окна
            this.Text = "ВетЦентр «Лапа»";
            this.Size = new Size(400, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White; // Белый фон
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Заголовок
            Label lblTitle = new Label()
            {
                Text = "Вход в систему",
                Location = new Point(0, 30),
                Width = 385, // Ширина окна минус отступы
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.Teal
            };

            Label lblSubTitle = new Label()
            {
                Text = "ВетЦентр «Лапа»",
                Location = new Point(0, 70),
                Width = 385,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.Gray
            };

            // Поле Логин
            Label lblLogin = new Label() { Text = "Логин", Location = new Point(50, 130), Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.DimGray };
            txtLogin = new TextBox()
            {
                Location = new Point(50, 155),
                Width = 280,
                Font = new Font("Segoe UI", 12),
                BorderStyle = BorderStyle.FixedSingle
            };
            // Эффект подсказки для логина
            txtLogin.Text = "Введите логин...";
            txtLogin.ForeColor = Color.Gray;
            txtLogin.Enter += (s, e) => { if (txtLogin.Text == "Введите логин...") { txtLogin.Text = ""; txtLogin.ForeColor = Color.Black; } };
            txtLogin.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtLogin.Text)) { txtLogin.Text = "Введите логин..."; txtLogin.ForeColor = Color.Gray; } };

            // Поле Пароль
            Label lblPassword = new Label() { Text = "Пароль", Location = new Point(50, 210), Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.DimGray };
            txtPassword = new TextBox()
            {
                Location = new Point(50, 235),
                Width = 280,
                Font = new Font("Segoe UI", 12),
                BorderStyle = BorderStyle.FixedSingle
            };
            // Эффект подсказки для пароля
            txtPassword.Text = "Введите пароль...";
            txtPassword.ForeColor = Color.Gray;
            txtPassword.Enter += (s, e) => {
                if (txtPassword.Text == "Введите пароль...")
                {
                    txtPassword.Text = "";
                    txtPassword.ForeColor = Color.Black;
                    txtPassword.PasswordChar = '*';
                }
            };
            txtPassword.Leave += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    txtPassword.Text = "Введите пароль...";
                    txtPassword.ForeColor = Color.Gray;
                    txtPassword.PasswordChar = '\0';
                }
            };

            // Кнопка
            btnLogin = new Button()
            {
                Text = "Войти",
                Location = new Point(50, 310),
                Width = 280,
                Height = 45,
                BackColor = Color.Teal,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            // Добавляем элементы на форму
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblSubTitle);
            this.Controls.Add(lblLogin);
            this.Controls.Add(txtLogin);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            // Убираем подсказки из полей при проверке
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (login == "Введите логин..." || password == "Введите пароль...")
            {
                MessageBox.Show("Пожалуйста, заполните все поля.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT Роль, ФИО FROM Пользователи WHERE Логин = @login AND Пароль = @password";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string role = reader["Роль"].ToString();
                                string fullName = reader["ФИО"].ToString();

                                MainForm main = new MainForm(role, fullName);
                                main.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Неверный логин или пароль.", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка подключения к БД: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}