using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace Course_2.SQL
{
    public partial class SqlPanel : UserControl
    {
        private readonly DbContext _context;
        private DataTable _lastResult;

        public SqlPanel(DbContext context)
        {
            InitializeComponent();
            _context = context ?? throw new ArgumentNullException(nameof(context));
            InitUi();
            LoadPresets();
        }


        private void InitUi()
    {
        // Настройки редактора (дополнительно к Designer)
        txtSql.Font = new System.Drawing.Font("Consolas", 10);
        txtSql.AcceptsTab = true;
        txtSql.WordWrap = false;
        txtSql.ScrollBars = ScrollBars.Both;

        // События
        btnExecute.Click += BtnExecute_Click;
        btnExport.Click += BtnExport_Click;

        // При выборе пресета подставляем текст в редактор
        presetQueries.SelectedIndexChanged += (s, e) =>
        {
            if (presetQueries.SelectedItem != null)
                txtSql.Text = presetQueries.SelectedItem.ToString();
        };
    }
    private void LoadPresets()
        {
            presetQueries.Items.Clear();
            presetQueries.Items.Add("SELECT * FROM City;");
            presetQueries.Items.Add(@"SELECT * FROM orders
WHERE repair_cost > 1000 AND repair_cost < 1500
AND EXTRACT (YEAR FROM hire_date) = EXTRACT(YEAR FROM CURRENT_DATE);");
            presetQueries.Items.Add(@"SELECT * FROM product
WHERE service_life < 3
OR name LIKE 'A%'
OR name LIKE '3%';");
            presetQueries.SelectedIndex = 0;
        }

        private void BtnLoadPreset_Click(object sender, EventArgs e)
        {
            if (presetQueries.SelectedItem != null)
                txtSql.Text = presetQueries.SelectedItem.ToString();
        }

        private async void BtnExecute_Click(object sender, EventArgs e)
        {
            await ExecuteSqlAsync();
        }

        private async Task ExecuteSqlAsync()
        {
            var sql = txtSql.Text?.Trim();
            if (string.IsNullOrWhiteSpace(sql))
            {
                MessageBox.Show("Запрос пуст.", "SQL", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnExecute.Enabled = false;
            lblStatus.Text = "Выполняется...";
            try
            {
                // Выполняем синхронный helper в фоновом потоке
                var dt = await Task.Run(() => Course_2.SQL.SQLDataTable.ExecuteSqlToDataTable(sql));
                _lastResult = dt;
                dgvResults.DataSource = dt;
                lblStatus.Text = $"Готово. Строк: {dt.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выполнения запроса: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Ошибка";
            }
            finally
            {
                btnExecute.Enabled = true;
            }
        }


        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (_lastResult == null || _lastResult.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog { Filter = "CSV files (*.csv)|*.csv", FileName = "export.csv" };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                ExportDataTableToCsv(_lastResult, sfd.FileName);
                MessageBox.Show("Экспорт завершён.", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportDataTableToCsv(DataTable table, string filePath, char separator = ',')
        {
            var sb = new StringBuilder();
            var columnNames = table.Columns.Cast<DataColumn>().Select(c => EscapeCsv(c.ColumnName, separator));
            sb.AppendLine(string.Join(separator, columnNames));
            foreach (DataRow row in table.Rows)
            {
                var fields = table.Columns.Cast<DataColumn>().Select(c => EscapeCsv(row[c]?.ToString() ?? string.Empty, separator));
                sb.AppendLine(string.Join(separator, fields));
            }
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        private string EscapeCsv(string s, char separator)
        {
            if (s.Contains(separator) || s.Contains('"') || s.Contains('\n') || s.Contains('\r'))
                return $"\"{s.Replace("\"", "\"\"")}\"";
            return s;
        }
    }
}