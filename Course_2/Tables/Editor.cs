using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace Course_2.Tables
{
    public static class Editor
    {
        // Добавил параметр entityType — нужен для ForeignKeyHelper
        public static Control CreateEditor(PropertyInfo prop, IEnumerable<object> entityList, DbContext ctx, Type entityType)
        {
            var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

            // ID поле — readonly ComboBox
            if (prop.Name.Equals("Id", StringComparison.OrdinalIgnoreCase))
            {
                return new ComboBox
                {
                    Width = 200,
                    Name = prop.Name,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Enabled = false
                };
            }

            // Внешний ключ — делегируем ForeignKeyHelper (передаём ctx и entityType)
            if (prop.Name.StartsWith("Id") && (targetType == typeof(int) || targetType == typeof(Guid)))
            {
                var fkEditor = ForeignKey_replace.CreateFkEditor(ctx, entityType, prop);
                if (fkEditor != null)
                {
                    fkEditor.Width = 200;
                    fkEditor.Name = prop.Name;
                    return fkEditor;
                }

                // фолбэк: пустой ComboBox, если helper вернул null
                return new ComboBox { Width = 200, Name = prop.Name, DropDownStyle = ComboBoxStyle.DropDownList };
            }

            // Boolean
            if (targetType == typeof(bool))
            {
                var cbBool = new ComboBox
                {
                    Width = 200,
                    Name = prop.Name,
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                cbBool.Items.AddRange(new object[] { true, false });
                return cbBool;
            }

            // DateTime
            if (targetType == typeof(DateTime))
            {
                return new DateTimePicker
                {
                    Width = 200,
                    Name = prop.Name,
                    Format = DateTimePickerFormat.Short
                };
            }

            // Целые числа
            if (targetType == typeof(int) || targetType == typeof(long) || targetType == typeof(short))
            {
                return new NumericUpDown
                {
                    Width = 200,
                    Name = prop.Name,
                    DecimalPlaces = 0,
                    Maximum = decimal.MaxValue
                };
            }

            // Дробные числа
            if (targetType == typeof(decimal) || targetType == typeof(double) || targetType == typeof(float))
            {
                return new NumericUpDown
                {
                    Width = 200,
                    Name = prop.Name,
                    DecimalPlaces = 2,
                    Maximum = decimal.MaxValue
                };
            }

            // По умолчанию — ComboBox с автодополнением по существующим значениям
            var cb = new ComboBox
            {
                Width = 200,
                Name = prop.Name,
                DropDownStyle = ComboBoxStyle.DropDown
            };

            try
            {
                var values = entityList
                    .Select(e => prop.GetValue(e)?.ToString())
                    .Where(v => !string.IsNullOrWhiteSpace(v))
                    .Distinct()
                    .ToArray();

                if (values.Length > 0)
                    cb.Items.AddRange(values);
            }
            catch
            {
                // безопасно игнорируем ошибки чтения значений
            }

            return cb;
        }
    }
}
