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
    public TableControl()
    {
        InitializeComponent();
        btnAdd.Paint += (s, e) => RoundButton(btnAdd);
        btnDelete.Paint += (s, e) => RoundButton(btnDelete);
        btnUpdate.Paint += (s, e) => RoundButton(btnUpdate);
        btnClear.Paint += (s, e) => RoundButton(btnClear);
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

        GenerateEditorControls(_entityType); 
        txtSearch.TextChanged += txtSearch_Search;
        foreach (DataGridViewColumn col in dataGridView.Columns)
        {
            col.SortMode = DataGridViewColumnSortMode.Automatic;
        }

    }
    private void dataGridView_SelectionChanged(object sender, EventArgs e)
    {
        if (dataGridView.CurrentRow != null)
        {
            var entity = dataGridView.CurrentRow.DataBoundItem;
            EditorValue.FillControls(entity, _entityType, panelEditor);
        }
    }
    private void txtSearch_Search(object sender, EventArgs e)
    {
        string query = txtSearch.Text; 
        var all = ((IEnumerable<object>)GetSet()).ToList();

        var filtered = Search.SearchEntities(all, _entityType, query);
        dataGridView.DataSource = filtered;
        HideNavigationColumns();
    }
    private void GenerateEditorControls(Type entityType)
    {
        var entityList = ((IEnumerable<object>)GetSet()).ToList();
        EditorPanel.EditorControls(panelEditor, entityType, _context, entityList);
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
    private void btnAdd_Click(object sender, EventArgs e)
    {
        try
        {
            var entity = CRUD.CreateEntity(_entityType, panelEditor);
            _context.Add(entity);
            _context.SaveChanges();
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        var entity = dataGridView.CurrentRow?.DataBoundItem;
        if (entity == null) return;

        try
        {
            CRUD.UpdateEntity(entity, _entityType, panelEditor);
            _context.SaveChanges();
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при обновлении: {ex.Message}", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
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
