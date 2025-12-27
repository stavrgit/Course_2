using System;
using System.Windows.Forms;
using Npgsql;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ServiceCenter.Login
{
    public partial class LoginControl : UserControl
    {
        public event EventHandler<(string Username, string Role)> Authenticated;

        public LoginControl()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            var username = txtUser.Text.Trim();
            var password = txtPass.Text.Trim();

            var connString = $"Host=127.0.0.1;Port=5432;Database=Service_center;Username={username};Password={password}";
            try
            {
                using var conn = new NpgsqlConnection(connString);
                conn.Open();
                using var cmd = new NpgsqlCommand("SELECT current_user;", conn);
                var role = cmd.ExecuteScalar()?.ToString();
                Authenticated?.Invoke(this, (username, role));
            }
            catch
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LnkForgot_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Для восстановления пароля обратитесь к администратору.", "Забыли пароль?");
        }
    }
}
