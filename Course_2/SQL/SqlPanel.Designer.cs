using System.ComponentModel;


namespace Course_2.SQL
{
    partial class SqlPanel
    {
        private IContainer components = null;
        private SplitContainer splitContainerMain;
        private Panel panelTop;
        private ComboBox presetQueries;
        private Button btnExecute;
        private Button btnExport;
        private TextBox txtSql;
        private DataGridView dgvResults;
        private Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            splitContainerMain = new SplitContainer();
            txtSql = new TextBox();
            panelTop = new Panel();
            presetQueries = new ComboBox();
            btnExecute = new Button();
            btnExport = new Button();
            dgvResults = new DataGridView();
            lblStatus = new Label();
            ((ISupportInitialize)splitContainerMain).BeginInit();
            splitContainerMain.Panel1.SuspendLayout();
            splitContainerMain.Panel2.SuspendLayout();
            splitContainerMain.SuspendLayout();
            panelTop.SuspendLayout();
            ((ISupportInitialize)dgvResults).BeginInit();
            SuspendLayout();
            // 
            // splitContainerMain
            // 
            splitContainerMain.Dock = DockStyle.Fill;
            splitContainerMain.Location = new Point(0, 0);
            splitContainerMain.Name = "splitContainerMain";
            splitContainerMain.Orientation = Orientation.Horizontal;
            // 
            // splitContainerMain.Panel1
            // 
            splitContainerMain.Panel1.Controls.Add(txtSql);
            splitContainerMain.Panel1.Controls.Add(panelTop);
            // 
            // splitContainerMain.Panel2
            // 
            splitContainerMain.Panel2.Controls.Add(dgvResults);
            splitContainerMain.Panel2.Controls.Add(lblStatus);
            splitContainerMain.Size = new Size(800, 600);
            splitContainerMain.SplitterDistance = 426;
            splitContainerMain.TabIndex = 0;
            // 
            // txtSql
            // 
            txtSql.AcceptsTab = true;
            txtSql.Dock = DockStyle.Fill;
            txtSql.Font = new Font("Consolas", 10F);
            txtSql.Location = new Point(0, 36);
            txtSql.Multiline = true;
            txtSql.Name = "txtSql";
            txtSql.ScrollBars = ScrollBars.Both;
            txtSql.Size = new Size(800, 390);
            txtSql.TabIndex = 0;
            txtSql.WordWrap = false;
            txtSql.TextChanged += txtSql_TextChanged;
            // 
            // panelTop
            // 
            panelTop.Controls.Add(presetQueries);
            panelTop.Controls.Add(btnExecute);
            panelTop.Controls.Add(btnExport);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Padding = new Padding(6);
            panelTop.Size = new Size(800, 36);
            panelTop.TabIndex = 1;
            // 
            // presetQueries
            // 
            presetQueries.DropDownStyle = ComboBoxStyle.DropDownList;
            presetQueries.Location = new Point(6, 6);
            presetQueries.Name = "presetQueries";
            presetQueries.Size = new Size(360, 28);
            presetQueries.TabIndex = 0;
            // 
            // btnExecute
            // 
            btnExecute.AutoSize = true;
            btnExecute.Location = new Point(366, 4);
            btnExecute.Name = "btnExecute";
            btnExecute.Size = new Size(206, 32);
            btnExecute.TabIndex = 1;
            btnExecute.Text = "Выполнить";
            // 
            // btnExport
            // 
            btnExport.AutoSize = true;
            btnExport.Location = new Point(567, 4);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(230, 30);
            btnExport.TabIndex = 2;
            btnExport.Text = "Экспорт";
            // 
            // dgvResults
            // 
            dgvResults.AllowUserToAddRows = false;
            dgvResults.AllowUserToDeleteRows = false;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResults.ColumnHeadersHeight = 29;
            dgvResults.Dock = DockStyle.Fill;
            dgvResults.Location = new Point(0, 0);
            dgvResults.Name = "dgvResults";
            dgvResults.ReadOnly = true;
            dgvResults.RowHeadersWidth = 51;
            dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResults.Size = new Size(800, 146);
            dgvResults.TabIndex = 0;
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.Location = new Point(0, 146);
            lblStatus.Name = "lblStatus";
            lblStatus.Padding = new Padding(6, 0, 0, 0);
            lblStatus.Size = new Size(800, 24);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Готово";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // SqlPanel
            // 
            Controls.Add(splitContainerMain);
            Name = "SqlPanel";
            Size = new Size(800, 600);
            splitContainerMain.Panel1.ResumeLayout(false);
            splitContainerMain.Panel1.PerformLayout();
            splitContainerMain.Panel2.ResumeLayout(false);
            ((ISupportInitialize)splitContainerMain).EndInit();
            splitContainerMain.ResumeLayout(false);
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((ISupportInitialize)dgvResults).EndInit();
            ResumeLayout(false);
        }
    }
}