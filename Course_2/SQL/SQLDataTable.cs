using System;
using System.Collections.Generic;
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

        public static DataTable ExecuteSqlToDataTable(string sql, Dictionary<string, object> parameters = null)
        {
            if (string.IsNullOrWhiteSpace(sql))
                return new DataTable();

           
            if (IsSqlInjectionAttempt(sql))
            {
                throw new SecurityException("Обнаружена попытка SQL-инъекции!");
            }

            var dt = new DataTable();
            using var context = new Service_center();
            using DbConnection conn = context.Database.GetDbConnection();

            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                using var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                cmd.CommandType = CommandType.Text;
                cmd.CommandTimeout = 30; 

              
                if (parameters != null && parameters.Count > 0)
                {
                    foreach (var param in parameters)
                    {
                        var dbParam = cmd.CreateParameter();
                        dbParam.ParameterName = param.Key;
                        dbParam.Value = param.Value ?? DBNull.Value;

                      
                        if (param.Value != null)
                        {
                            var type = param.Value.GetType();
                            dbParam.DbType = GetDbType(type);
                        }

                        cmd.Parameters.Add(dbParam);
                    }
                }

                using var reader = cmd.ExecuteReader();
                dt.Load(reader);
                return dt;
            }
            catch (Exception ex)
            {

                LogError($"SQL Error: {ex.Message}", sql, parameters);
                throw new ApplicationException("Произошла ошибка при выполнении запроса.", ex);
            }
        }


        public static DataTable ExecuteStoredProcedure(string procedureName, Dictionary<string, object> parameters = null)
        {
            if (string.IsNullOrWhiteSpace(procedureName))
                throw new ArgumentException("Имя процедуры не может быть пустым", nameof(procedureName));

          
            if (!IsValidObjectName(procedureName))
                throw new SecurityException("Некорректное имя процедуры");

            var dt = new DataTable();
            using var context = new Service_center();
            using DbConnection conn = context.Database.GetDbConnection();

            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                using var cmd = conn.CreateCommand();
                cmd.CommandText = procedureName;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 60; 

                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        var dbParam = cmd.CreateParameter();
                        dbParam.ParameterName = param.Key;
                        dbParam.Value = param.Value ?? DBNull.Value;
                        cmd.Parameters.Add(dbParam);
                    }
                }

                using var reader = cmd.ExecuteReader();
                dt.Load(reader);
                return dt;
            }
            catch (Exception ex)
            {
                LogError($"Stored Procedure Error: {ex.Message}", procedureName, parameters);
                throw;
            }
        }


        public static DataTable SafeQuery(string queryTemplate, params object[] args)
        {
            var parameters = new Dictionary<string, object>();
            var sqlBuilder = new StringBuilder();
            var parts = queryTemplate.Split('?');

            for (int i = 0; i < parts.Length - 1; i++)
            {
                sqlBuilder.Append(parts[i]);
                sqlBuilder.Append($"@p{i}");
                parameters.Add($"@p{i}", args[i]);
            }
            sqlBuilder.Append(parts[parts.Length - 1]);

            return ExecuteSqlToDataTable(sqlBuilder.ToString(), parameters);
        }

        private static bool IsSqlInjectionAttempt(string sql)
        {
            if (string.IsNullOrWhiteSpace(sql))
                return false;

            var sqlLower = sql.ToLowerInvariant();

            var dangerousPatterns = new[]
            {
                "--",                 
                "/*", "*/",           
                ";",                   
                "xp_", "sp_",          
                "exec ", "execute ",     
                "union ",               
                "insert ", "update ", "delete ",
                "drop ", "truncate ", "alter ", 
                "shutdown", "shutdowns",
                "waitfor delay",         
                "1=1", "1 = 1",          
                "or 1=", "or 1 =",
                "' or '1'='1",
                "char(", "nchar(",       
                "0x",                    
            };

            foreach (var pattern in dangerousPatterns)
            {
                if (sqlLower.Contains(pattern))
                {
                 
                    if (pattern == "--" && !IsMaliciousComment(sqlLower))
                        continue;
                    if (pattern == ";" && !IsMultipleStatement(sqlLower))
                        continue;
                    if ((pattern == "exec " || pattern == "execute ") && IsExecStoredProcedure(sqlLower))
                        continue;

                    return true;
                }
            }

   
            int singleQuoteCount = sql.Count(c => c == '\'');
            int doubleQuoteCount = sql.Count(c => c == '"');

            if (singleQuoteCount > 20 || doubleQuoteCount > 20) 
                return true;

            return false;
        }


        private static bool IsMaliciousComment(string sql)
        {
  
            var lines = sql.Split('\n');
            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (trimmed.StartsWith("--"))
                {
           
                    continue;
                }
                else if (trimmed.Contains("--"))
                {
                   
                    var parts = trimmed.Split(new[] { "--" }, 2, StringSplitOptions.None);
                    if (parts.Length > 1 && parts[0].Contains('\''))
                    {
         
                        return true;
                    }
                }
            }
            return false;
        }
        private static bool IsMultipleStatement(string sql)
        {
         
            var statements = sql.Split(';');
            if (statements.Length > 2) 
                return true;

            if (statements.Length == 2)
            {
                var afterSemicolon = statements[1].Trim();
                return !string.IsNullOrWhiteSpace(afterSemicolon) &&
                       !afterSemicolon.StartsWith("--");
            }

            return false;
        }


        private static bool IsExecStoredProcedure(string sql)
        {
            var match = System.Text.RegularExpressions.Regex.Match(
                sql,
                @"(exec|execute)\s+([a-zA-Z_][a-zA-Z0-9_]*)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            if (match.Success)
            {
                var procName = match.Groups[2].Value;
                return IsValidObjectName(procName);
            }

            return false;
        }

        private static bool IsValidObjectName(string name)
        {
            
            if (string.IsNullOrWhiteSpace(name))
                return false;

     
            if (!char.IsLetter(name[0]) && name[0] != '_')
                return false;

 
            foreach (char c in name)
            {
                if (!char.IsLetterOrDigit(c) && c != '_' && c != '@' && c != '#' && c != '$')
                    return false;
            }

            var reservedWords = new[]
            {
                "select", "insert", "update", "delete", "drop", "create",
                "alter", "exec", "execute", "union", "join", "where",
                "from", "table", "database", "procedure", "function"
            };

            return !reservedWords.Contains(name.ToLowerInvariant());
        }

        
        private static DbType GetDbType(Type type)
        {
            if (type == typeof(string)) return DbType.String;
            if (type == typeof(int)) return DbType.Int32;
            if (type == typeof(long)) return DbType.Int64;
            if (type == typeof(decimal)) return DbType.Decimal;
            if (type == typeof(double)) return DbType.Double;
            if (type == typeof(DateTime)) return DbType.DateTime;
            if (type == typeof(bool)) return DbType.Boolean;
            if (type == typeof(Guid)) return DbType.Guid;
            if (type == typeof(byte[])) return DbType.Binary;
            return DbType.Object;
        }

        private static void LogError(string message, string sql = null, Dictionary<string, object> parameters = null)
        {
            try
            {
                var logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";

                if (!string.IsNullOrEmpty(sql))
                {
  
                    var safeSql = sql.Length > 500 ? sql.Substring(0, 500) + "..." : sql;
                    logMessage += $"\nSQL: {safeSql}";
                }

                if (parameters != null)
                {
                    logMessage += $"\nParameters: {string.Join(", ", parameters.Select(p => $"{p.Key}={p.Value}"))}";
                }

                var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs", "sql_errors.log");
                Directory.CreateDirectory(Path.GetDirectoryName(logPath));
                File.AppendAllText(logPath, logMessage + "\n\n", Encoding.UTF8);
            }
            catch
            {
              
            }
        }
        public static void ExportDataTableToCsv(DataTable table, string filePath, char separator = ',')
        {
            if (table == null)
                throw new ArgumentNullException(nameof(table));

            if (!IsValidFileName(filePath))
                throw new ArgumentException("Некорректное имя файла", nameof(filePath));

            if (table.Rows.Count > 100000 || table.Columns.Count > 100)
                throw new InvalidOperationException("Таблица слишком большая для экспорта");

            using var sw = new StreamWriter(filePath, false, Encoding.UTF8);

            var columnNames = table.Columns.Cast<DataColumn>()
                .Select(c => EscapeCsv(SanitizeForCsv(c.ColumnName), separator));
            sw.WriteLine(string.Join(separator, columnNames));
            foreach (DataRow row in table.Rows)
            {
                var fields = table.Columns.Cast<DataColumn>()
                    .Select(c => EscapeCsv(SanitizeForCsv(row[c]?.ToString() ?? string.Empty), separator));
                sw.WriteLine(string.Join(separator, fields));
            }
        }

        private static string SanitizeForCsv(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;
            var dangerousChars = new[] { '\0', '\r', '\n', '\t', '=', '+', '-', '@' };
            var result = input;

            foreach (var c in dangerousChars)
            {
                result = result.Replace(c.ToString(), " ");
            }

            result = System.Text.RegularExpressions.Regex.Replace(result, @"\s+", " ");

            return result.Trim();
        }
        private static bool IsValidFileName(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return false;

            var fileName = Path.GetFileName(filePath);
            var invalidChars = Path.GetInvalidFileNameChars();

            if (fileName.IndexOfAny(invalidChars) >= 0)
                return false;
            var dangerousExtensions = new[] { ".exe", ".bat", ".cmd", ".ps1", ".sh", ".js", ".vbs" };
            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            if (dangerousExtensions.Contains(extension))
                return false;

            return true;
        }
        private static string EscapeCsv(string s, char separator)
        {
            if (string.IsNullOrEmpty(s))
                return string.Empty;

            if (s.Contains(separator) || s.Contains('"') || s.Contains('\n') || s.Contains('\r'))
                return $"\"{s.Replace("\"", "\"\"")}\"";

            return s;
        }
        public static DataTable GetPaginatedData(string baseQuery, int pageNumber, int pageSize,
                                                Dictionary<string, object> parameters = null,
                                                string orderBy = "Id")
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > 1000) pageSize = 100; 

            var sql = $@"
                {baseQuery}
                ORDER BY {SanitizeOrderBy(orderBy)}
                OFFSET {(pageNumber - 1) * pageSize} ROWS
                FETCH NEXT {pageSize} ROWS ONLY";

            return ExecuteSqlToDataTable(sql, parameters);
        }
        private static string SanitizeOrderBy(string orderBy)
        {
            if (string.IsNullOrWhiteSpace(orderBy))
                return "[Id]";
            var sanitized = System.Text.RegularExpressions.Regex.Replace(
                orderBy,
                @"[^a-zA-Z0-9\s\.\,\[\]\(\)]",
                "");

            return string.IsNullOrWhiteSpace(sanitized) ? "[Id]" : sanitized;
        }
    }

  
    public class SecurityException : Exception
    {
        public SecurityException(string message) : base(message) { }
        public SecurityException(string message, Exception inner) : base(message, inner) { }
    }
}