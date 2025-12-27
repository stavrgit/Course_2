partial class TableControl
{
    private System.Windows.Forms.DataGridView dataGridView;
    private System.Windows.Forms.Panel panelEditor;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnUpdate;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Button btnClear;
    private System.Windows.Forms.TextBox txtSearch;  
    private System.Windows.Forms.Label label_search;


    private void InitializeComponent()
    {
        dataGridView = new DataGridView();
        panelEditor = new Panel();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnClear = new Button();
        txtSearch = new TextBox();
        label_search = new Label();
        ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
        SuspendLayout();
        // 
        // dataGridView
        // 
        dataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dataGridView.BackgroundColor = Color.MediumSlateBlue;
        dataGridView.ColumnHeadersHeight = 29;
        dataGridView.Location = new Point(10, 10);
        dataGridView.Name = "dataGridView";
        dataGridView.RowHeadersWidth = 51;
        dataGridView.Size = new Size(795, 270);
        dataGridView.TabIndex = 0;
        dataGridView.DataError += dataGridView_DataError;
        dataGridView.SelectionChanged += dataGridView_SelectionChanged;
        // 
        // panelEditor
        // 
        panelEditor.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        panelEditor.BackColor = Color.Indigo;
        panelEditor.ForeColor = SystemColors.ButtonFace;
        panelEditor.Location = new Point(41, 291);
        panelEditor.Name = "panelEditor";
        panelEditor.Size = new Size(493, 150);
        panelEditor.TabIndex = 1;
        // 
        // btnAdd
        // 
        btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnAdd.BackColor = Color.MediumSlateBlue;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(578, 307);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(90, 30);
        btnAdd.TabIndex = 2;
        btnAdd.Text = "Добавить";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;
        // 
        // btnUpdate
        // 
        btnUpdate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnUpdate.BackColor = Color.MediumSlateBlue;
        btnUpdate.FlatAppearance.BorderSize = 0;
        btnUpdate.FlatStyle = FlatStyle.Flat;
        btnUpdate.ForeColor = Color.White;
        btnUpdate.Location = new Point(578, 386);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(90, 30);
        btnUpdate.TabIndex = 3;
        btnUpdate.Text = "Обновить";
        btnUpdate.UseVisualStyleBackColor = false;
        btnUpdate.Click += btnUpdate_Click;
        // 
        // btnDelete
        // 
        btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnDelete.BackColor = Color.MediumSlateBlue;
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(691, 307);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(90, 30);
        btnDelete.TabIndex = 4;
        btnDelete.Text = "Удалить";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;
        // 
        // btnClear
        // 
        btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnClear.BackColor = Color.MediumSlateBlue;
        btnClear.FlatAppearance.BorderSize = 0;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.ForeColor = Color.White;
        btnClear.Location = new Point(691, 387);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(94, 29);
        btnClear.TabIndex = 5;
        btnClear.Text = "Очистить";
        btnClear.UseVisualStyleBackColor = false;
        btnClear.Click += btnClear_Click;
        // 
        // txtSearch
        // 
        txtSearch.Anchor = AnchorStyles.Bottom;
        txtSearch.BackColor = Color.MediumSlateBlue;
        txtSearch.ForeColor = SystemColors.Info;
        txtSearch.Location = new Point(265, 494);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(253, 27);
        txtSearch.TabIndex = 6;
        // 
        // label_search
        // 
        label_search.Anchor = AnchorStyles.Bottom;
        label_search.AutoSize = true;
        label_search.Location = new Point(364, 471);
        label_search.Name = "label_search";
        label_search.Size = new Size(52, 20);
        label_search.TabIndex = 7;
        label_search.Text = "Поиск";
        // 
        // TableControl
        // 
        Controls.Add(label_search);
        Controls.Add(txtSearch);
        Controls.Add(btnClear);
        Controls.Add(dataGridView);
        Controls.Add(panelEditor);
        Controls.Add(btnAdd);
        Controls.Add(btnUpdate);
        Controls.Add(btnDelete);
        Name = "TableControl";
        Size = new Size(815, 544);
        ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
            this.ClientRectangle,
            Color.Black, Color.Gray,
            45f))
        {
            e.Graphics.FillRectangle(brush, this.ClientRectangle);
        }
    }
    private void RoundButton(Button btn)
    {
        int radius = 15;
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        path.AddArc(0, 0, radius, radius, 180, 90);
        path.AddArc(btn.Width - radius, 0, radius, radius, 270, 90);
        path.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90);
        path.AddArc(0, btn.Height - radius, radius, radius, 90, 90);
        path.CloseAllFigures();
        btn.Region = new Region(path);
    }
}
