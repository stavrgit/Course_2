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
        dataGridView.ColumnHeadersHeight = 29;
        dataGridView.Location = new Point(123, 19);
        dataGridView.Name = "dataGridView";
        dataGridView.RowHeadersWidth = 51;
        dataGridView.Size = new Size(600, 250);
        dataGridView.TabIndex = 0;
        dataGridView.DataError += dataGridView_DataError;
        dataGridView.SelectionChanged += dataGridView_SelectionChanged;
        // 
        // panelEditor
        // 
        panelEditor.Location = new Point(41, 291);
        panelEditor.Name = "panelEditor";
        panelEditor.Size = new Size(493, 150);
        panelEditor.TabIndex = 1;
        // 
        // btnAdd
        // 
        btnAdd.Location = new Point(578, 307);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(90, 30);
        btnAdd.TabIndex = 2;
        btnAdd.Text = "Добавить";
        btnAdd.Click += btnAdd_Click;
        // 
        // btnUpdate
        // 
        btnUpdate.Location = new Point(578, 386);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(90, 30);
        btnUpdate.TabIndex = 3;
        btnUpdate.Text = "Обновить";
        btnUpdate.Click += btnUpdate_Click;
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(691, 307);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(90, 30);
        btnDelete.TabIndex = 4;
        btnDelete.Text = "Удалить";
        btnDelete.Click += btnDelete_Click;
        // 
        // btnClear
        // 
        btnClear.Location = new Point(691, 387);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(94, 29);
        btnClear.TabIndex = 5;
        btnClear.Text = "Очистить";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += btnClear_Click;
        // 
        // txtSearch
        // 
        txtSearch.Location = new Point(265, 494);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(253, 27);
        txtSearch.TabIndex = 6;
        // 
        // label_search
        // 
        label_search.AutoSize = true;
        label_search.Location = new Point(373, 471);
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
}
