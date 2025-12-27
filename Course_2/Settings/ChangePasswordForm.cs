using Npgsql;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Course_2.Settings
{
    public partial class ChangePasswordForm : Form
    {
        private readonly string _connString = "Host=localhost;Username=postgres;Password=your_db_password;Database=your_db";
        public string CurrentUsername { get; set; }

        public ChangePasswordForm()
        {
            InitializeComponent();
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOld.Text) ||
                string.IsNullOrWhiteSpace(txtNew.Text) ||
                string.IsNullOrWhiteSpace(txtConfirm.Text))
            {
                MessageBox.Show("Заполните все поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtNew.Text != txtConfirm.Text)
            {
                MessageBox.Show("Новый пароль и подтверждение не совпадают!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtNew.Text.Length < 5)
            {
                MessageBox.Show("Пароль должен быть не менее 8 символов.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool ok = CheckOldPassword(CurrentUsername, txtOld.Text);
                if (!ok)
                {
                    MessageBox.Show("Текущий пароль неверен.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                SaveNewPassword(CurrentUsername, txtNew.Text);

                MessageBox.Show("Пароль успешно изменён!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при смене пароля: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool CheckOldPassword(string username, string oldPassword)
        {
            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT password_hash FROM users WHERE username = @u", conn))
                {
                    cmd.Parameters.AddWithValue("u", username);
                    var dbObj = cmd.ExecuteScalar();
                    if (dbObj == null || dbObj == DBNull.Value) return false;

                    string stored = dbObj.ToString(); 
                    return VerifyPassword(oldPassword, stored);
                }
            }
        }

        private void SaveNewPassword(string username, string newPassword)
        {
            string combined = HashPassword(newPassword);

            using (var conn = new NpgsqlConnection(_connString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("UPDATE users SET password_hash = @p, password_changed_at = @t WHERE username = @u", conn))
                {
                    cmd.Parameters.AddWithValue("p", combined);
                    cmd.Parameters.AddWithValue("t", DateTime.UtcNow);
                    cmd.Parameters.AddWithValue("u", username);
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0) throw new InvalidOperationException("Пользователь не найден или не удалось обновить пароль.");
                }
            }
        }
        private string HashPassword(string password)
        {
            const int saltSize = 16;
            const int hashSize = 32;
            const int iterations = 100_000;

            using (var rng = RandomNumberGenerator.Create())
            {
                var salt = new byte[saltSize];
                rng.GetBytes(salt);

                using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                {
                    var hash = pbkdf2.GetBytes(hashSize);
                    string saltB64 = Convert.ToBase64String(salt);
                    string hashB64 = Convert.ToBase64String(hash);
                    return $"{saltB64}:{hashB64}";
                }
            }
        }

        private bool VerifyPassword(string password, string stored)
        {
            if (string.IsNullOrEmpty(stored)) return false;
            var parts = stored.Split(':');
            if (parts.Length != 2) return false;

            var salt = Convert.FromBase64String(parts[0]);
            var expectedHash = Convert.FromBase64String(parts[1]);

            const int hashSize = 32;
            const int iterations = 100_000;

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
            {
                var actualHash = pbkdf2.GetBytes(hashSize);
                return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
            }
        }

        private void ChangePasswordForm_Load(object sender, EventArgs e)
        {
           
        }
    }
}
