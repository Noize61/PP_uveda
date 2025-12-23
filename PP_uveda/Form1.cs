using Npgsql;
using System;
using System.Windows.Forms;

namespace PP_uveda
{
    public partial class Form1 : Form
    {
        private string connectionString = "Host=localhost;Username=postgres;Password=04172;Database=uveda";

        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;

            try
            {
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Заполните все поля!");
                    return;
                }

                if (AuthenticateUser(username, password))
                {
                    MessageBox.Show($"Добро пожаловать, {UserSession.Username}! Ваша роль: {UserSession.CurrentRole}");
                    Form f2 = new Form2();
                    this.Hide();
                    f2.Show();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private bool AuthenticateUser(string username, string password)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                // Запрашиваем роль пользователя из колонки user_role
                string query = "SELECT user_role FROM DB_USERS WHERE user_login = @Username AND user_password = @Password";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", password);

                    object result = command.ExecuteScalar();

                    if (result != null)
                    {
                        // Сохраняем данные в глобальную сессию
                        UserSession.Username = username;
                        UserSession.CurrentRole = result.ToString();
                        return true;
                    }
                    return false;
                }
            }
        }
    }
}