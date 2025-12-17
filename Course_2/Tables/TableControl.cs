using Microsoft.EntityFrameworkCore;
using System;
using Course_2.Data;
using System.Data;
using System.ComponentModel;
using Course_2.Models;
using System.Globalization;
using System.Windows.Forms;
using Course_2.Tables;
public partial class TableControl : UserControl
{
    private DbContext _context;
    private Type _entityType;
    private readonly Dictionary<string, Control> _editControls = new();
    private Object _currentEntity;

    public TableControl()
    {
        InitializeComponent();
    }

    public void Initialize(DbContext context, Type entityType)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _entityType = entityType ?? throw new ArgumentNullException(nameof(entityType));

        dataGridView.SelectionChanged += dataGridView_SelectionChanged;
        LoadData();
        dataGridView.AllowUserToAddRows = false;
        ReplaceForeignKeysWithReadableNames();
        ApplyRussianHeaders();

        GenerateEditorControls(_entityType); // ← строим структуру один раз
        txtSearch.TextChanged += txtSearch_Search;

    }
    private void dataGridView_SelectionChanged(object sender, EventArgs e)
    {
        if (dataGridView.CurrentRow != null)
        {
            _currentEntity = dataGridView.CurrentRow.DataBoundItem;
            FillEditorFields(_currentEntity);
        }
    }

    private Dictionary<string, bool> _sortState = new(); 

    private void dataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
    {
        string columnName = dataGridView.Columns[e.ColumnIndex].DataPropertyName;
        var list = ((IEnumerable<object>)GetSet()).ToList();

        if (string.IsNullOrEmpty(columnName)) return;

        var prop = _entityType.GetProperty(columnName);
        if (prop == null) return;

        bool ascending = !_sortState.TryGetValue(columnName, out var prevAsc) || !prevAsc;

        Func<object, object?> keySelector = entity =>
        {
            try { return prop.GetValue(entity); }
            catch { return null; }
        };

        List<object> sorted;
        try
        {
            sorted = ascending
                ? list.OrderBy(keySelector).ToList()
                : list.OrderByDescending(keySelector).ToList();
        }
        catch
        {
            Func<object, string> strKey = entity =>
            {
                var v = keySelector(entity);
                return v?.ToString() ?? string.Empty;
            };

            sorted = ascending
                ? list.OrderBy(strKey).ToList()
                : list.OrderByDescending(strKey).ToList();
        }

        dataGridView.DataSource = sorted;
        _sortState[columnName] = ascending;
    }



    private void txtSearch_Search(object sender, EventArgs e)
    {
        string query = txtSearch.Text?.Trim() ?? string.Empty;
        var all = ((IEnumerable<object>)GetSet()).ToList();

        if (string.IsNullOrEmpty(query))
        {
            dataGridView.DataSource = all;
            return;
        }

        var filtered = all.Where(entity =>
            _entityType.GetProperties().Any(prop =>
            {
                var val = prop.GetValue(entity);
                if (val == null) return false;

                string text = val.ToString() ?? string.Empty;

                // сравнение с учётом кириллицы
                return text.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0;
            })).ToList();

        dataGridView.DataSource = filtered;
    }
    private void GenerateEditorControls(Type entityType)
    {
        panelEditor.Controls.Clear();
        panelEditor.AutoScroll = true;

        int y = 10;
        var entityList = ((IEnumerable<object>)GetSet()).ToList();

        foreach (var prop in entityType.GetProperties())
        {
            var type = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

            if (!prop.PropertyType.IsValueType && prop.PropertyType != typeof(string))
                continue;

            var label = new Label
            {
                Text = HeaderLocalizer.GetHeader(entityType, prop.Name),
                Location = new Point(10, y + 3),
                AutoSize = true
            };
            panelEditor.Controls.Add(label);

            Control inputControl;

            // ID
            if (prop.Name.Equals("Id", StringComparison.OrdinalIgnoreCase))
            {
                inputControl = new ComboBox
                {
                    Location = new Point(150, y),
                    Width = 200,
                    Name = prop.Name,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Enabled = false
                };
            }
            // FK — делегируем в ForeignKeyHelper
            else if (prop.Name.StartsWith("Id") && (type == typeof(int) || type == typeof(Guid)))
            {
                inputControl = ForeignKey_replace.CreateFkEditor(_context, entityType, prop);
                inputControl.Location = new Point(150, y);
                inputControl.Width = 200;
                inputControl.Name = prop.Name;
            }
            // Boolean
            else if (type == typeof(bool))
            {
                inputControl = new ComboBox
                {
                    Items = { true, false },
                    Location = new Point(150, y),
                    Width = 200,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Name = prop.Name
                };
            }
            // DateTime
            else if (type == typeof(DateTime))
            {
                inputControl = new DateTimePicker
                {
                    Location = new Point(150, y),
                    Width = 200,
                    Format = DateTimePickerFormat.Short,
                    Name = prop.Name
                };
            }
            // Обычные поля
            else
            {
                var cb = new ComboBox
                {
                    Location = new Point(150, y),
                    Width = 200,
                    DropDownStyle = ComboBoxStyle.DropDown,
                    Name = prop.Name
                };

                var values = entityList
                    .Select(e => prop.GetValue(e)?.ToString())
                    .Where(v => !string.IsNullOrWhiteSpace(v))
                    .Distinct()
                    .ToArray();

                cb.Items.AddRange(values);
                inputControl = cb;
            }

            panelEditor.Controls.Add(inputControl);
            y += 35;
        }
    }

    private void FillEditorFields(object entity)
    {
        if (entity == null) return;

        foreach (var prop in _entityType.GetProperties())
        {
            var control = panelEditor.Controls.Find(prop.Name, true).FirstOrDefault();
            if (control == null) continue;

            var value = prop.GetValue(entity);
            if (value == null) continue;

            switch (control)
            {
                case ComboBox cb:
                    if (!cb.Enabled) // ID поле
                    {
                        cb.Items.Clear();
                        cb.Items.Add(value?.ToString());
                        cb.SelectedIndex = 0;
                    }
                    else if (cb.DataSource != null)
                        cb.SelectedValue = value;
                    else
                        cb.Text = value?.ToString();
                    break;

                case DateTimePicker dtp:
                    if (value is DateTime dt)
                        dtp.Value = dt;
                    break;
            }
        }
    }

    private object GetSet()
    {
        var setMethod = typeof(DbContext)
            .GetMethods()
            .First(m => m.Name == "Set" && m.IsGenericMethod && m.GetParameters().Length == 0);

        var genericSet = setMethod.MakeGenericMethod(_entityType);
        return genericSet.Invoke(_context, null)!;
    }

    private void LoadData()
    {
        dynamic set = GetSet(); 
        var list = ((IEnumerable<object>)set).ToList(); 

        dataGridView.DataSource = new BindingList<object>(list);
        dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        HideNavigationColumns();
    }

    

    private void ReplaceColumn(string columnName, DataGridViewColumn newColumn)
    {
        var oldColumn = dataGridView.Columns[columnName];
        if (oldColumn == null)
            return;

        int oldIndex = oldColumn.Index;

        newColumn.Name = oldColumn.Name;
        newColumn.DataPropertyName = oldColumn.DataPropertyName;

        dataGridView.Columns.RemoveAt(oldIndex);
        dataGridView.Columns.Insert(oldIndex, newColumn);
    }


    private void ReplaceForeignKeysWithReadableNames()
    {
        foreach (var fkProp in _entityType.GetProperties())
        {
            if (!fkProp.Name.StartsWith("Id") || !(fkProp.PropertyType == typeof(int) || fkProp.PropertyType == typeof(int?)))
                continue;

            var fkColumn = ForeignKey_replace.CreateFkColumn(_context, _entityType, fkProp);
            if (fkColumn != null)
                ReplaceColumn(fkProp.Name, fkColumn);
        }
    }




    private void ApplyRussianHeaders()
    {
        foreach (DataGridViewColumn column in dataGridView.Columns)
        {
            column.HeaderText = HeaderLocalizer.GetHeader(_entityType, column.Name) ?? column.Name;
        }
    }

    private object? GetComboBoxValue(System.Reflection.PropertyInfo prop, ComboBox cb)
    {
        var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

        if (cb.DataSource != null && !string.IsNullOrEmpty(cb.ValueMember))
        {
            var val = cb.SelectedValue;
            return val == null || val == DBNull.Value ? null : Convert.ChangeType(val, targetType);
        }

        var text = cb.Text?.Trim();
        if (string.IsNullOrEmpty(text)) return null;

        try
        {
            if (targetType == typeof(string)) return text;
            if (targetType == typeof(int)) return int.Parse(text);
            if (targetType == typeof(decimal)) return decimal.Parse(text);
            if (targetType == typeof(double)) return double.Parse(text);
            if (targetType == typeof(float)) return float.Parse(text);
            if (targetType == typeof(bool)) return bool.Parse(text);
            if (targetType == typeof(DateTime)) return DateTime.Parse(text);
            return Convert.ChangeType(text, targetType);
        }
        catch
        {
            return null;
        }
    }



    private void btnAdd_Click(object sender, EventArgs e)
    {
        var entity = Activator.CreateInstance(_entityType);

        foreach (var prop in _entityType.GetProperties())
        {
            if (prop.Name.Equals("Id", StringComparison.OrdinalIgnoreCase))
                continue;

            var control = panelEditor.Controls.Find(prop.Name, true).FirstOrDefault();
            if (control == null) continue;

            object? newValue = null;
            var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

            try
            {
                switch (control)
                {
                    case ComboBox cb:
                        if (cb.DataSource != null)
                        {
                            // FK поле
                            newValue = cb.SelectedValue;
                        }
                        else if (!string.IsNullOrWhiteSpace(cb.Text))
                        {
                            if (targetType == typeof(DateOnly))
                                newValue = DateOnly.ParseExact(cb.Text, "dd.MM.yyyy", CultureInfo.InvariantCulture);
                            else
                                newValue = Convert.ChangeType(cb.Text, targetType);
                        }
                        break;

                    case DateTimePicker dtp:
                        if (targetType == typeof(DateOnly))
                            newValue = DateOnly.FromDateTime(dtp.Value);
                        else
                            newValue = dtp.Value;
                        break;

                    case NumericUpDown nud:
                        newValue = Convert.ChangeType(nud.Value, targetType);
                        break;

                    case TextBox tb:
                        if (!string.IsNullOrWhiteSpace(tb.Text))
                        {
                            if (targetType == typeof(DateOnly))
                                newValue = DateOnly.ParseExact(tb.Text, "dd.MM.yyyy", CultureInfo.InvariantCulture);
                            else
                                newValue = Convert.ChangeType(tb.Text, targetType);
                        }
                        break;
                }


                if (newValue != null)
                    prop.SetValue(entity, newValue);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении поля {prop.Name}: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        try
        {
            _context.Add(entity);
            _context.SaveChanges();
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }




    private void btnUpdate_Click(object sender, EventArgs e)
    {
        var entity = dataGridView.CurrentRow?.DataBoundItem;
        if (entity == null) return;

        foreach (var prop in _entityType.GetProperties())
        {
            if (prop.Name.Equals("Id", StringComparison.OrdinalIgnoreCase))
                continue;

            var control = panelEditor.Controls.Find(prop.Name, true).FirstOrDefault();
            if (control == null) continue;

            object? newValue = null;
            var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

            try
            {
                switch (control)
                {
                    case ComboBox cb:
                        if (cb.DataSource != null)
                        {
                            // FK поле
                            newValue = cb.SelectedValue;
                        }
                        else if (!string.IsNullOrWhiteSpace(cb.Text))
                        {
                            if (targetType == typeof(DateOnly))
                                newValue = DateOnly.ParseExact(cb.Text, "dd.MM.yyyy", CultureInfo.InvariantCulture);
                            else
                                newValue = Convert.ChangeType(cb.Text, targetType);
                        }
                        break;

                    case DateTimePicker dtp:
                        if (targetType == typeof(DateOnly))
                            newValue = DateOnly.FromDateTime(dtp.Value);
                        else
                            newValue = dtp.Value;
                        break;

                    case NumericUpDown nud:
                        newValue = Convert.ChangeType(nud.Value, targetType);
                        break;

                    case TextBox tb:
                        if (!string.IsNullOrWhiteSpace(tb.Text))
                        {
                            if (targetType == typeof(DateOnly))
                                newValue = DateOnly.ParseExact(tb.Text, "dd.MM.yyyy", CultureInfo.InvariantCulture);
                            else
                                newValue = Convert.ChangeType(tb.Text, targetType);
                        }
                        break;
                }

                if (newValue != null)
                    prop.SetValue(entity, newValue);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении поля {prop.Name}: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        try
        {
            _context.SaveChanges();
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }




    private void btnDelete_Click(object sender, EventArgs e)
    {
        var entity = dataGridView.CurrentRow?.DataBoundItem;
        if (entity == null) return;

        var result = MessageBox.Show("Вы уверены, что хотите удалить выбранную запись?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (result != DialogResult.Yes) return;

        try
        {
            _context.Remove(entity);
            _context.SaveChanges();
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }




    private void dataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
    {
        e.ThrowException = false;
    }

    private void HideNavigationColumns()
    {
        foreach (DataGridViewColumn column in dataGridView.Columns)
        {
            var type = column.ValueType;

            if (!type.IsValueType && type != typeof(string))
            {
                column.Visible = false;
            }
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ICollection<>))
            {
                column.Visible = false;
            }
        }
    }

    private void dataGridView_SortCompare(object sender, DataGridViewSortCompareEventArgs e)
    {
        e.SortResult = string.Compare(e.CellValue1?.ToString(), e.CellValue2?.ToString());
        e.Handled = true;
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        txtSearch.Text = "";
        LoadData();
    }


}
