using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

public static class ForeignKey_replace
{
    // Возвращает DataGridViewComboBoxColumn для отображения FK в гриде
    public static DataGridViewComboBoxColumn CreateFkColumn(DbContext ctx, Type entityType, PropertyInfo fkProp)
    {
        if (ctx == null || entityType == null || fkProp == null) return null;

        string navPropName = fkProp.Name + "Navigation";
        var navProp = entityType.GetProperty(navPropName) ?? entityType.GetProperty(fkProp.Name.Replace("Id", ""));
        if (navProp == null) return null;

        Type navType = navProp.PropertyType;
        var setMethod = typeof(DbContext).GetMethod("Set", Type.EmptyTypes)?.MakeGenericMethod(navType);
        if (setMethod == null) return null;

        var dbSet = (IEnumerable<object>)setMethod.Invoke(ctx, null)!;
        var idProp = navType.GetProperty("Id") ?? navType.GetProperty("id");
        var displayProp = navType.GetProperty("FullName")
                       ?? navType.GetProperty("Name")
                       ?? navType.GetProperty("Title")
                       ?? navType.GetProperties().FirstOrDefault(p => p.PropertyType == typeof(string));

        if (idProp == null || displayProp == null) return null;

        return new DataGridViewComboBoxColumn
        {
            DataPropertyName = fkProp.Name,
            HeaderText = fkProp.Name,
            DataSource = dbSet.ToList(),
            ValueMember = idProp.Name,
            DisplayMember = displayProp.Name,
            DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        };
    }
    public static ComboBox CreateFkEditor(DbContext ctx, Type entityType, PropertyInfo fkProp)
    {
        if (ctx == null || entityType == null || fkProp == null) return null;

        string navPropName = fkProp.Name + "Navigation";
        var navProp = entityType.GetProperty(navPropName) ?? entityType.GetProperty(fkProp.Name.Replace("Id", ""));
        if (navProp == null) return null;

        Type navType = navProp.PropertyType;
        var setMethod = typeof(DbContext).GetMethod("Set", Type.EmptyTypes)?.MakeGenericMethod(navType);
        if (setMethod == null) return null;

        var dbSet = (IEnumerable<object>)setMethod.Invoke(ctx, null)!;
        var displayProp = navType.GetProperty("FullName")
                       ?? navType.GetProperty("Name")
                       ?? navType.GetProperty("Title")
                       ?? navType.GetProperties().FirstOrDefault(p => p.PropertyType == typeof(string));

        var cb = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 200
        };

        try
        {
            cb.DataSource = dbSet.ToList();
            cb.DisplayMember = displayProp?.Name ?? "Id";
            cb.ValueMember = "Id";
        }
        catch
        {
            cb.DataSource = null;
        }

        return cb;
    }
}
