
using Course_2.Data;
using Course_2.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Windows.Forms;
using Course_2.Tables;

namespace Course_2
{
    public partial class Form1 : Form
    {
        private DbContext _context;
        private Type _currentEntityType;
        private BindingSource _bindingSource;
        private Panel _currentEditPanel;
        private DataGridView _dataGridView;
        private Panel _buttonsPanel;
        private Panel _editPanel;
        private Panel _contentPanel;
        private EntityTableManager _tableManager;


        // Элементы для редактирования
        private Dictionary<string, Control> _editControls = new Dictionary<string, Control>();
        private object _currentEntity;

        public Form1()
        {
            InitializeComponent();
            InitializeDatabase();
            _tableManager = new EntityTableManager(_context);
        }

        private void InitializeDatabase()
        {
            _context = new Service_center();
            _context.Database.EnsureCreated();
        }

        private void ShowTable(Type entityType)
        {
            var control = _tableManager.CreateControl(entityType);
            panelMain.Controls.Clear();
            panelMain.Controls.Add(control);
        }

        private void городToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(City));
        }
        private void улицаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(Street));
        }
        private void сотрудникToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(Worker));
        }

        private void трудоваяКнижкаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(EmploymentRecord));
        }

        private void спецаильностьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(Specialization));
        }

        private void должностьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(Post));
        }

        private void квалификацияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(Qualification));
        }

        private void местоРаботыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(Workplace));
        }

        private void производительToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(Manufacturer));
        }

        private void странаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(Country));
        }

        private void маркаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(Brand));
        }

        private void типToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(ProductType));
        }

        private void изделиеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(Product));
        }

        private void маркаToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(BrandSpare));
        }

        private void запчастиToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(Spare));
        }

        private void заказToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(Order));
        }

        private void изделияяВЗаказеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(ProductOrder));
        }

        private void запчастиВЗаказеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(SpareOrder));
        }

        private void неисправностиВЗаказеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(DefectOrder));
        }

        private void неисправностьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(Defect));
        }

        private void физЛицаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(Individual));
        }

        private void юрЛицаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(LegalEntity));
        }

        private void дисконтнаяКартаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(DiscountCard));
        }

        // MainForm.cs
        // Предположим, в MainForm есть поле: private readonly DbContext _context;
        private void sQLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Очистим основную панель и вставим SqlPanel
            panelMain.Controls.Clear();

            var sqlPanel = new Course_2.SQL.SqlPanel(_context) { Dock = DockStyle.Fill };
            panelMain.Controls.Add(sqlPanel);
        }
    }
}