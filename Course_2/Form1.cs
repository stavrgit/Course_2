using Course_2.Data;
using Course_2.Models;
using Microsoft.EntityFrameworkCore;
using ServiceCenter.Login;
using Course_2.Login;
using Course_2.Settings;
using Course_2.Analitics;

namespace Course_2
{
    public partial class Form1 : Form
    {
        private DbContext _context;
        private string _userRole;
        private string _currentUserName;

        public Form1()
        {
            InitializeComponent();
            InitializeDatabase();
            menuStrip1.Visible = false;
            ShowLogin();
        }

        private void InitializeDatabase()
        {
            _context = new Service_center();
            _context.Database.EnsureCreated();
        }

        private void ShowLogin()
        {
            menuStrip1.Visible = false;
            var login = new LoginControl();
            Dock = DockStyle.None;   // не прилипает к краям
            Anchor = AnchorStyles.None; // не растягивается


            // Центрируем внутри panelMain
            login.Left = (panelMain.ClientSize.Width - login.Width) / 2;
            login.Top = (panelMain.ClientSize.Height - login.Height) / 2;

            // При изменении размера панели — пересчитываем позицию
            panelMain.Resize += (s, e) =>
            {
                login.Left = (panelMain.ClientSize.Width - login.Width) / 2;
                login.Top = (panelMain.ClientSize.Height - login.Height) / 2;
            };

            login.Authenticated += (sender, args) =>
            {
                _currentUserName = args.Username;
                _userRole = args.Role;
                panelMain.Controls.Clear();
                menuStrip1.Visible = true;
                RoleAccess.Apply(_userRole, menuStrip1);
            };
            menuStrip1.Refresh();
            panelMain.Controls.Clear();
            panelMain.Controls.Add(login);
        }




        private void ShowTable(Type entityType)
        {
            var control = new TableControl();
            control.Initialize(_context, entityType);
            control.Dock = DockStyle.Fill;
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

        private void банкToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(Bank));
        }

        private void договорToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTable(typeof(Contract));
        }
        private void sQLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();

            var sqlPanel = new Course_2.SQL.SqlPanel(_context) { Dock = DockStyle.Fill };
            panelMain.Controls.Add(sqlPanel);
        }

        private void настрйокиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var settingsForm = new SettingsForm(this))
            {
                settingsForm.ShowDialog();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            ShowLogin();
        }

   
        private AnalyticsControl? _analyticsControl;

        // обработчик меню
        private void аналитикаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                // Удаляем старый контрол и корректно освобождаем ресурсы
                if (_analyticsControl != null)
                {
                    panelMain.Controls.Remove(_analyticsControl);
                    _analyticsControl.Dispose();
                    _analyticsControl = null;
                }

                // Создаём новый контрол (используем конструктор без аргументов)
                _analyticsControl = new AnalyticsControl()
                {
                    Dock = DockStyle.Fill
                };

                panelMain.Controls.Add(_analyticsControl);
                _analyticsControl.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось открыть аналитику: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }






        private void руководствоПользователяToolStripMenuItem_Click(object sender, EventArgs e)
        {
            References.OpenLocalHelp();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            References.OpenProgramOverview();
        }

        private void сменитьПарольToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(_currentUserName))
            {
                MessageBox.Show("Пользователь не авторизован.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var dlg = new ChangePasswordForm())
            {
                dlg.CurrentUsername = _currentUserName; 
                var result = dlg.ShowDialog(this);
                if (result == DialogResult.OK)
                {
                    MessageBox.Show("Пароль успешно изменён.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}