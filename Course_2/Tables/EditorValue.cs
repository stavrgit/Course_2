using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Course_2.Tables
{
    public static class EditorValue
    {
        public static void FillControls(object entity, Type entityType, Panel panel)
        {
            foreach (var prop in entityType.GetProperties())
            {
                var control = panel.Controls[prop.Name];
                if (control == null) continue;

                var value = prop.GetValue(entity);

                switch (control)
                {
                    case ComboBox cb:
                        if (prop.Name.StartsWith("Id", StringComparison.OrdinalIgnoreCase))
                        {
                            cb.SelectedValue = value ?? -1; 
                        }
                        else if (prop.Name.Equals("Id", StringComparison.OrdinalIgnoreCase))
                        {
                            cb.Items.Clear();
                            if (value != null) cb.Items.Add(value.ToString());
                            cb.SelectedIndex = cb.Items.Count > 0 ? 0 : -1;
                        }
                        else
                        {
                            cb.Text = value?.ToString() ?? string.Empty;
                        }
                        break;

                    case DateTimePicker dtp:
                        ApplyDateToPicker(dtp, value);
                        break;

                    case NumericUpDown nud:
                        if (value != null) nud.Value = Convert.ToDecimal(value);
                        break;

                    default:
                        control.Text = value?.ToString() ?? string.Empty;
                        break;
                }
            }
        }

        private static void ApplyDateToPicker(DateTimePicker dtp, object value)
        {
            if (value is DateTime dt)
            {
                dtp.Value = dt;
                dtp.Checked = true;
            }
            else if (value is DateTime)
            {
                dtp.Value = (DateTime)value;
                dtp.Checked = true;
            }
            else if (value is DateTime?)
            {
                var dtNullable = (DateTime?)value;
                if (dtNullable.HasValue)
                {
                    dtp.Value = dtNullable.Value;
                    dtp.Checked = true;
                }
                else
                {
                    dtp.Checked = false;
                }
            }
            else if (value is DateOnly)
            {
                var dateOnly = (DateOnly)value;
                dtp.Value = dateOnly.ToDateTime(TimeOnly.MinValue);
                dtp.Checked = true;
            }
            else if (value is DateOnly?)
            {
                var dateOnlyNullable = (DateOnly?)value;
                if (dateOnlyNullable.HasValue)
                {
                    dtp.Value = dateOnlyNullable.Value.ToDateTime(TimeOnly.MinValue);
                    dtp.Checked = true;
                }
                else
                {
                    dtp.Checked = false;
                }
            }
            else
            {
                dtp.Checked = false;
            }
        }



        public static object? ReadValue(PropertyInfo prop, Control control)
        {
            var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

            switch (control)
            {
                case ComboBox cb:
                    if (cb.DataSource != null)
                        return cb.SelectedValue;
                    if (!string.IsNullOrWhiteSpace(cb.Text))
                        return Convert.ChangeType(cb.Text, targetType);
                    break;

                case DateTimePicker dtp:
                    return dtp.Value;

                case NumericUpDown nud:
                    return Convert.ChangeType(nud.Value, targetType);

                case TextBox tb:
                    if (!string.IsNullOrWhiteSpace(tb.Text))
                        return Convert.ChangeType(tb.Text, targetType);
                    break;
            }

            return null;
        }
    }

}
