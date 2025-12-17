using System;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Text;
using Course_2.Data;
using Microsoft.EntityFrameworkCore;

namespace Course_2.SQL
{
    public static class SQLDataTable
    {
        // Синхронный, простой вариант: создаёт новый контекст на каждый вызов
        public static DataTable ExecuteSqlToDataTable(string sql)
        {
            if (string.IsNullOrWhiteSpace(sql)) return new DataTable();

            var dt = new DataTable();

            // Service_center — твой DbContext, создаём новый экземпляр
            using var context = new Service_center();
            using DbConnection conn = context.Database.GetDbConnection();

            if (conn.State != System.Data.ConnectionState.Open) conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.CommandType = System.Data.CommandType.Text;

            using var reader = cmd.ExecuteReader();
            dt.Load(reader);
            return dt;
        }

        // Экспорт в CSV (как у тебя было)
        public static void ExportDataTableToCsv(DataTable table, string filePath, char separator = ',')
        {
            if (table == null) throw new ArgumentNullException(nameof(table));
            using var sw = new StreamWriter(filePath, false, Encoding.UTF8);
            var columnNames = table.Columns.Cast<DataColumn>().Select(c => EscapeCsv(c.ColumnName, separator));
            sw.WriteLine(string.Join(separator, columnNames));
            foreach (DataRow row in table.Rows)
            {
                var fields = table.Columns.Cast<DataColumn>().Select(c => EscapeCsv(row[c]?.ToString() ?? string.Empty, separator));
                sw.WriteLine(string.Join(separator, fields));
            }
        }

        private static string EscapeCsv(string s, char separator)
        {
            if (s.Contains(separator) || s.Contains('"') || s.Contains('\n') || s.Contains('\r'))
                return $"\"{s.Replace("\"", "\"\"")}\"";
            return s;
        }
    }
}
